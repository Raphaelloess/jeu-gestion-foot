# Cycle 2.6, lot 2 : sortir ou tenir (R119 à R125)

SOURCE : **principes défensifs de Raphaël du 2026-12-16** (`recherche/tactique/09-principes-de-raphael-defense.md` : collectifs 1 « protéger prioritairement l'axe » et 2 « coulisser selon le ballon », pour la partie « compenser les joueurs qui sortent » ; individuels 1 « cadrer sans se jeter » et 2 « orienter son corps ») et son retour sur le lot 1 allumé (« les défenseurs centraux sortent trop tôt et trop fort sur le porteur, ça laisse beaucoup trop d'espace derrière eux, et les latéraux ne participent pas beaucoup ; il faut un juste milieu entre essayer de récupérer le ballon et fermer les espaces ; la défense ne doit pas systématiquement tenter de reprendre la balle ») ; priorité 2 de Raphaël du 2026-12-16 (« qui sort sur le porteur ? à quel moment ? selon quel angle ? qui compense son déplacement ? quelles autres menaces doivent être couvertes ? ») ; chapitre 7 du doc (« Duels et défense », « Placement sans ballon ») ; chapitre 6 (curseurs `effort_pressing` et `serrage_marquage`) ; `recherche/tactique/08-comportements-defense-attaque.md` (sujet 1 : A1 à A4, A8 ; sujet 2 : A2, A15 ; sujet 3 : A7, A8, A10 ; sujet 4 : A3, A8, A9) ; fiches 02 (D1, D4, D6), 04 (G1 à G3, repères 1, 3, 4) et 05 (T1, T2) ; diagnostic du contrôleur de réalisme (`memoire/seances/2026-12-16-cycle-2-6-diagnostic/qualite-realisme.md`, signal 3 et exemples). Règles voisines : `01-etapes-1-2.md` (R8, R22, R28, R29, R47, R75 à R80, R97 à R102, R106, R107, R114, R115) et `02-cycle-2-6-lot-1-fermeture-des-lignes.md` (R116 à R118).

CE QUE LE JOUEUR CHERCHE À FAIRE : que ses défenseurs ne se jettent pas sur le porteur. Un central ne sort que si le porteur est à sa portée et qu'un partenaire couvre derrière lui ; sinon il tient sa ligne. Celui qui sort arrive en ralentissant, ferme l'intérieur, et la ligne, latéraux compris, se resserre derrière lui.

> **Note de relecture technique (2026-12-16, `design-technique`, lot 2) : VERDICT à préciser, sans blocage.** Les sept règles sont codables une fois acceptées les précisions P1 à P14 (chacune a une proposition). La plus importante est P1 : R123 et R119 doivent aussi jouer dans le test du cas (e). Sinon une désignation est refaite à chaque pas. Deux scènes ne montrent pas ce qu'elles annoncent et sont à reprendre. Dans S76 `il-avance`, A6, déjà sur le porteur, garde la sortie. Dans S77 `il-fuit`, A6, que le porteur vient chercher, prend la sortie. Le constat de S72 `cote` dépend de l'arrondi du dribble à 2 m. Les nombres corrigés sont marqués « [relecture] » en section 6. Le détail est dans la section « RELECTURE TECHNIQUE 2026-12-16 (lot 2) », en fin de fichier. Le programme `calculs/declenchement_pression.py` fait foi. Il n'a **jamais été lancé**.

> **Renvoi (2026-12-20)** : la sortie pendant le vol du ballon (point E) et une partie des déclencheurs du lot 4 sont spécifiées dans `04-chantier-1-pressing-sur-la-passe.md` (R126, R127). Deux retouches du lot y figurent aussi : R128 corrige l'aller-retour de R119 (relecture CTO, point 4) et R130 ne garde, dans R124, que la composante de fuite du porteur (point 5). R129 est une marge de maintien du désigné.

> **Renvoi (2026-12-21)** : `07-chantier-4-defense-collective.md` propose d'allumer le lot avec le chantier 4 (option `--avec-defense-collective`) : R119 seulement avec R128, R124 seulement avec R130, R123 avec une mesure d'ablation. R121 et R125 y sont portées dans la zone de danger (R153, R154).

Écrit le 2026-12-16 par `design-tactique`, **révisé le même jour après le retour de Raphaël sur le lot 1** (validé 11 sur 11, puis vu allumé en match). **Spécification seulement.** Rien n'est codé, `agents.json` n'est pas touché. Aucun chiffre n'est visé : les nombres du diagnostic sont des signaux.

## En bref, pour Raphaël

Ton retour a trois morceaux. Chacun a sa règle, avec son interrupteur, toutes éteintes par défaut :

| Ce que tu as vu | Règle | En une phrase |
|---|---|---|
| Les centraux sortent **trop tôt** | **R123 Profondeur de sortie** (nouvelle) | Un défenseur de la ligne ne sort que si le point où il rencontre le porteur est à 5 m au plus devant sa ligne (cran 3 d'`effort_pressing`). Plus loin, il tient la ligne et c'est un milieu qui sort, ou personne. |
| ... et laissent un trou derrière eux | **R119 Sortir ou tenir** (gardée) | Il ne sort que si un partenaire de la ligne peut prendre sa place derrière lui à temps. |
| Ils sortent **trop fort** | **R124 Cadrer sans se jeter** (nouvelle) | Celui qui sort ralentit en approchant : plus il est près de son point, plus il va lentement. Il ne lâche jamais un porteur qui file. |
| (et l'angle) | **R120 L'angle de sortie** (précisée) | Il se pose sur la passe vers l'avant la plus dangereuse. S'il n'y en a pas et que le porteur est sur un côté, il se pose côté intérieur : il ferme l'axe et laisse la touche. |
| Qui compense ? | **R121 Le couvreur** (gardée) | Le premier arrivé au point derrière le sortant, dans sa ligne : un central ou un latéral. |
| Les **latéraux** participent peu | **R125 La ligne se resserre** (nouvelle) | Quand un défenseur de la ligne sort, les autres se rapprochent du couvreur : aucun intervalle de plus de 10 m. Le latéral rentre, et peut devenir le couvreur. |
| Les autres menaces | **R122 La ligne se partage les attaquants** (gardée) | Un attaquant par défenseur, le plus dangereux d'abord. |

**« Ne pas toujours chercher à reprendre le ballon. »** Le lot y répond en trois endroits. Le central ne sort plus de loin (R123). Celui qui sort arrive sans se jeter (R124). Sans couverture, il retarde au lieu de tacler, comme aujourd'hui (R102). Le moment où le bloc presse vraiment (passe en retrait, contrôle raté) relève du lot 4 (déclencheurs), qui n'est pas spécifié ici.

**Ce que le moteur ne sait pas faire, dit franchement.** Le moteur n'a pas d'orientation du corps : le « trois-quarts » ne peut se traduire que par **l'endroit** où le défenseur se pose (R120). Le moteur ne fait pas non plus payer une approche trop rapide : rien ne fait glisser un défenseur lancé au-delà du porteur, et la feinte (R47) ne lit pas la vitesse du défenseur. R124 change donc **le temps** que met le sortant, pas l'issue du duel. C'est le point K.

## 0. Le défaut, et ce que le lot ne fait pas

**Ce qui se passe aujourd'hui** (code lu : `LeDefenseurDesigne.cs`, `SortirSurLePorteur.cs`, `CompenserUnPartenaireDepasse.cs`) :
- **Qui** : R115, le premier arrivé au point de cadrage K (à 2 m du porteur, vers le centre du but), en deux rangs. Rang 1 : sa course jusqu'au point de rencontre tient dans son rayon de sortie (8 m au cran 3). Rang 2, faute de mieux : il a le porteur dans son rayon.
- **Jusqu'où** : rien ne regarde **la profondeur** de la sortie. Un central de rang 1 peut aller rencontrer le porteur à 8 m devant sa ligne (12 m au cran 5). C'est le « trop tôt » que tu as vu.
- **À quelle vitesse** : R76 donne l'allure 1. Le sortant court au maximum, et R8 ne le freine qu'au dernier moment, au plus fort (6 m/s² à attributs 50). À 2 m de sa cible, il va encore à près de 5 m/s. C'est le « trop fort ».
- **Quand** : dès qu'il y a un porteur, aux cas (a) à (e). **Rien ne regarde s'il y a quelqu'un derrière** au moment de sortir. R102 ne joue qu'après : un sortant non couvert ne tacle pas et se tient à 2 m. Signal : 36 % (graine 42) et 34 % (graine 18) des sorties sans partenaire côté but à moins de 15 m.
- **Angle** : toujours tout droit vers le centre du but.
- **Qui compense** : R79, le partenaire dont la place visée est la plus proche de la place quittée, qui fait la moitié du chemin. Il bouche la place au lieu de couvrir le sortant. Il peut être un milieu qui lâche l'adversaire qu'il gênait (S75).
- **Les latéraux** : seul le couvreur bouge. Les autres membres de la ligne gardent leur place ou leur marquage (R78). Quand le central sort et que l'autre central couvre, le latéral reste à 20 m de lui. C'est « les latéraux ne participent pas ».
- **Les autres menaces** : la ligne marque par R78, « l'adversaire le plus proche ». Deux défenseurs peuvent prendre le même attaquant.

**Ce que le lot ne fait pas, et pourquoi.**
- **La zone de danger** (ballon à 25 m ou moins du centre du but, R97) : rien ne change. R98 à R101 y jouent comme aujourd'hui. Les sept règles jouent **seulement hors zone**. L'exemple 4 du diagnostic n'est pas visé.
- **Le coulissement du bloc entier selon le ballon** (principe collectif 2) : c'est le lot 3. R125 ne resserre la ligne que **pendant la sortie d'un de ses membres**.
- **Les déclencheurs du pressing** (principe collectif 3 : passe en retrait, contrôle raté, mauvaise orientation ; « renoncer si les conditions disparaissent ») : c'est le lot 4.
- **Sortir pendant le vol du ballon** (A3, A9) : hors lot (point E).
- **La mesure de R115** (départ arrêté, retouche du va-et-vient éteinte par décision du 15) : inchangée.
- **Perdre le coureur côté aveugle** (fiche 08, point (c)) : hors lot.
- **Aucun rôle « le plus proche »** n'est ajouté. Deux sont retirés : R79 hors zone (par R121) et R78 pour la ligne (par R122).

## 1. Les comportements réels reproduits, et leur source

| N° | Comportement réel | Source et fiabilité | Règle |
|---|---|---|---|
| P1 | Le central sort sur un receveur entre les lignes **si sa position et le soutien derrière lui le permettent** ; sinon il « tient sa place dans la ligne » | A9 (FA, Euro 2020) ; sujet 4 de la fiche 08 ; fiches 04 et 05 (« sans soutien, retarder ») ; principe collectif 1 de Raphaël (« maintenir une couverture collective quand un joueur sort ») : **moyenne à forte**, aucune mesure | R119 |
| P2 | Le presseur arrive **de biais**, pour fermer en même temps la passe verticale ou la passe en retour | A3 ; A8 (« corps de côté ») : **moyenne**, aucune mesure d'angle | R120 |
| P3 | Parmi ceux qui ont accès, sort celui dont l'arrivée ferme la passe dangereuse (accès **et** angle) | Sujet 1 de la fiche 08 (A2, A3, A4) ; principe collectif 3 de Raphaël (« le mieux placé intervient ») : principe d'analystes, **pas de règle de fédération** | R115 + R120 |
| P4 | Un joueur presse, **ses voisins couvrent** derrière lui ; les rôles tournent | A1 ; D1 ; G1, G3 (« à bonne distance et sous un bon angle ») : **forte** pour les rôles, **aucune** distance | R121 |
| P5 | Le bloc se déplace « comme un groupe » derrière celui qui sort | A4, A2 ; principe collectif 2 de Raphaël (« compenser les joueurs qui sortent ») : **moyenne** | R121, R122, R125 |
| P6 | Lire **toutes** les menaces : chaque adversaire dangereux est pris par un seul | A8, A10, A1 : **moyenne** | R122 (avec R117) |
| P7 | Les appels des partenaires du porteur dissuadent les défenseurs de sortir | A10 : **faible** ; repris à travers P1 | R119 |
| P8 | **Ne pas sortir trop tôt** : le central ne va au-devant du receveur que s'il peut le gêner au contrôle ; « fermer d'abord la passe profonde, puis sortir » ; une sortie lointaine « ouvre l'espace sans gêner » | A3, A9 (« plutôt que de se précipiter », « intention de revenir ») ; sujet 4 de la fiche 08 ; principes collectifs 1 et 3 de Raphaël (« distinguer une vraie opportunité d'une sortie dangereuse pour le bloc ») : **moyenne**, **aucune distance** | R123 |
| P9 | **Cadrer sans se jeter** : ralentir en approchant, rester équilibré, « freiner par petits pas pour réagir au premier geste » ; retarder plutôt que tacler | G2 (FIFA) ; A9 ; fiche 04, repère 3 ; principe individuel 1 de Raphaël : **moyenne**, aucune mesure de vitesse | R124 (R102 pour le tacle) |
| P10 | **Fermer l'intérieur, laisser l'extérieur** : approche en angle, « force them wide », « avoid being beaten on the inside » | G2 ; fiche 04, repères 1 et 4 ; principe individuel 2 de Raphaël (« fermer prioritairement l'intérieur quand il est plus dangereux ») : **moyenne**. *Contre-exemple* : A7 montre un latéral en infériorité qui force vers l'intérieur, où un central attend | R120 |
| P11 | **Les latéraux se resserrent vers les centraux** ; le joueur loin du ballon rentre vers l'axe ; on laisse libres les zones près des touches | A15 (FIFA, Coupe du monde 2022 : latéraux « très près de leurs centraux pour protéger l'espace intérieur ») ; G1 (« tucks in centrally ») ; fiche 04, repère 4 (« le plus éloigné rentre vers l'axe ») ; sujet 2 de la fiche 08 ; principes collectifs 1 et 2 de Raphaël : **moyenne à forte** pour le sens, **aucune mesure** d'intervalle | R125 |

**Comment je lis tes principes** (lecture tranchée sur les sources, pas renvoyée à toi) : « protéger l'axe passe avant la volonté de récupérer tout de suite » (collectif 1) se lit comme un **ordre** entre règles. Le resserrement de la ligne (R125) passe après le marquage (R122) et l'emporte sur lui. C'est aussi ce que dit le sujet 2 de la fiche 08 : « on accepte de laisser libres les zones loin du ballon et près des touches ».

## 2. Comment le lot s'articule avec l'existant

| Règle existante | Ce que le lot en fait |
|---|---|
| R75, R76 (désignation, trois options) | **Gardées.** R123 et R119 retirent des candidats (un défenseur de la ligne trop loin ou non couvert). R120 change la cible de l'option « cadrer » (K devient K_a). R124 remplace « l'allure vaut 1 » de R76 hors zone, pour « cadrer » et « presser ». « Couper » ne change pas. |
| R8 (vitesse d'approche) | **Inchangée.** R124 ne touche que le plafond (allure × vitesse maximale) que R8 reçoit. R8 freine toujours pour s'arrêter exactement sur la cible. |
| R47 (dribble) | **Inchangée.** Le défenseur qui retarde ou qui approche défend toujours un dribble. R47 ne lit pas la vitesse du défenseur (point K). |
| R80 (tacle), R102 (retarder sans couverture) | **Gardées.** R102 reste la réponse « retarder plutôt que tacler » du principe individuel 1. Son point de cadrage devient K_a (R120), sa définition de « couvert » (8 m, côté but) ne change pas. R124 retarde le moment où R80 peut jouer, sans changer son test. |
| R114 (on ne tacle pas un ballon parti) | Inchangée, sans contact avec le lot. |
| R115 (premier arrivé au point côté but) | **Gardée.** Le point qu'elle mesure devient K_a(t) (R120). R119 et R123 se lisent sur sa mesure (t_J, M_J). R124 ne change **pas** la mesure : le choix reste fait sur la course à allure 1 (point 15). |
| R106, R107 | Gardées (R106 est remplacée par R115 pour le choix). Un membre de la ligne passé par le ballon revient en courant (R107), même si R125 a déplacé sa cible. |
| R79 (couverture hors zone) | **Remplacée** par R121. |
| R78 (marquage) | **Remplacée pour les membres de la ligne** (hors sortant et couvreur) par R122. |
| R97 à R101 (zone de danger) | **Inchangées.** |
| R116 à R118 (lot 1) | **Gardées.** Elles lisent ce que le lot 2 produit (section 7). |

**Ordre des corrections (complète R29 et l'ordre du lot 1).** Équipe sans ballon, ballon en jeu, hors mise en place, hors zone de danger :
1. Désignation : R115, avec R123 puis R119 sur les candidats membres de la ligne, et le point K_a de R120.
2. R21, R23, R24, R77, puis R78 pour tous, comme aujourd'hui.
3. La cible du sortant, calculée d'avance (R76 avec R120, R102).
4. **R121** (le couvreur, à la place de R79).
5. **R122** (la ligne, à la place de R78 pour ses membres autres que le sortant et le couvreur).
6. **R125** (le resserrement, si le sortant est membre de la ligne).
7. R116 à R118 (lot 1), puis R75 (la cible du sortant posée), avec l'allure de **R124**.

Le motif suit la règle de R29.

## 3. Les règles

Notations de `01-etapes-1-2.md` et du lot 1. Repère de l'équipe qui défend : u vers son propre but (u = 0 sur sa ligne de but), v en largeur. G = (0 ; 0), le centre de son but. P : position du porteur. dc = `defense.distance_cadrage` (2 m). « Durée de course » : la mesure de R115 en vigueur (départ arrêté, sans réaction, vitesse et accélération maximales de R7, depuis la position réelle). La **ligne** est celle de R22 ; **u_L** est son u visé après R77 (celui du meneur). Le **point de couverture** d'un point M est C(M) = M + `axe.distance_couverture` × (G − M) / |G − M|, ou G si M en est plus près. C'est la règle de R101, portée hors zone. s(cran) est la fonction de R75 (−1 au cran 1, 0 au cran 3, +1 au cran 5).

**Les candidats couvreurs d'un joueur J** (sert à R119 et R121) sont les joueurs de champ de son équipe autres que J, qui décident, ni éliminés (R84), ni envoyés au ballon (R57), ni « en anticipation » (R105) :
- si J est membre de la ligne : **les autres membres de la ligne**. Chacun est mesuré sur sa **projection** C_L = (u de sa cible après R77 ; v de C). Il reste dans la ligne et ne bouge qu'en largeur ;
- sinon : **les joueurs qui ne sont pas dans la ligne**, chacun mesuré sur C lui-même.

R123. [É2.6] [AV, point I] **Profondeur de sortie : un défenseur de la ligne ne va pas chercher le porteur loin devant elle (pas trop tôt).** À chaque désignation (cas (a), (b), (c), (e), (d) de R75 et R115), hors zone de danger, un candidat J **membre de la ligne** n'est retenu, au rang 1 comme au rang 2, que si son point de rencontre M_J (R115 ; au rang 2, le point de K(t) atteint par la même mesure) vérifie :
  **u(M_J) − u_L ≤ profondeur**, avec profondeur = `sortie.profondeur_ligne` × (1 + s(effort_pressing) × `defense.part_sortie`), borne comprise.
- Au cran 3 : 5 m. Au cran 1 : 2,5 m. Au cran 5 : 7,5 m. `effort_pressing` garde donc un effet sur les centraux : jusqu'où ils montent.
- Sinon, **J tient** : il n'est pas candidat à cette désignation et garde sa cible de placement (R77, R122, R125). Les autres candidats (milieux, attaquants, un autre membre de la ligne plus proche du porteur) sont choisis comme aujourd'hui. S'il n'en reste aucun, personne n'est désigné (R75 : « le bloc reste en place »).
- **Avec le porteur prolongé (R115), la règle lit « le porteur vient à moi ».** Un porteur qui conduit vers la ligne rapproche M_J. Le central sort dès que le point de rencontre entre dans la profondeur, pas avant. Un porteur arrêté à 9 m devant la ligne ne fait pas sortir le central.
- Un sortant déjà dehors n'est pas rappelé entre deux désignations. Mais à la désignation suivante (période, cas (d)), s'il ne passe plus le test, il n'est plus candidat, un autre est désigné et il revient dans la ligne. C'est « l'intention de revenir » de A9, sans va-et-vient de plus.
- R123 joue **avant** R119 : un candidat trop loin n'est pas testé pour la couverture.
- *Comportement réel* : P8, P1. **Sans source** : la valeur de 5 m (point 11), la mesure sur le point de rencontre plutôt que sur le porteur, le fait de la faire varier avec `effort_pressing` par le même facteur que le rayon de sortie.

R119. [É2.6] [AV, points A et B] **Sortir ou tenir : un défenseur de la ligne ne sort que s'il est couvert (le moment).** À chaque désignation, hors zone de danger, un candidat J **membre de la ligne** qui a passé R123 n'est retenu, au rang 1 comme au rang 2, que s'il est **couvert à la sortie** : un de ses candidats couvreurs Q atteint son point (la projection C_L de C(M_J)) en une durée de course **au plus égale à t_J**. M_J est le point de rencontre de J et t_J = k_J × 0,1 s sa mesure par R115.
- Sinon, **J tient**, comme en R123.
- Le test n'est fait qu'aux désignations, sur la photo, sans mémoire.
- Les milieux et les attaquants ne sont pas concernés. Leur sortie non couverte reste traitée par R102 (ils retardent à 2 m).
- *Ce que R119 vérifie, et ce qu'elle ne vérifie pas.* Elle vérifie que **la place derrière le sortant** est reprise à temps. Elle ne vérifie pas le reste de la ligne : c'est R125 qui referme l'intervalle que le couvreur laisse à son tour.
- *Comportement réel* : P1, P7. **Sans source** : la limite à la ligne, la comparaison « le couvreur arrive au plus tard quand le sortant arrive », le point de couverture à `axe.distance_couverture`.

R120. [É2.6] [AV, points C et M] **L'angle de sortie : fermer la passe la plus dangereuse, sinon l'intérieur (l'angle, et par lui le choix).** Hors zone de danger, pour l'équipe qui défend face au porteur P : les **menaces** sont celles du lot 1 (adversaire de champ autre que le porteur, pas hors jeu au sens de R62, point visé D_X par la formule de R37, gain g_X = V(D_X) − V(P) > 0). Pour chaque menace X, θ_X est l'angle entre (D_X − P) et (G − P). X* est la menace de plus grand g_X parmi celles où θ_X ≤ `sortie.angle_max` et |D_X − P| > dc. À égalité, le plus petit numéro. Alors :
- **Avec X*** : K_a = P + dc × (D_X* − P) / |D_X* − P|, à 2 m du porteur, sur la ligne de passe vers X*, toujours côté but.
- **Sans X*, porteur sur un côté** (|v_P| > `sortie.demi_largeur_axe`) : K_a est K tourné **vers l'intérieur** de `sortie.angle_interieur` autour de P. Autrement dit, K_a = P + dc × w, où w est le vecteur unitaire (G − P) / |G − P| tourné de cet angle dans le sens qui rapproche v de 0. Le sortant se pose entre le porteur et l'axe : il ferme l'intérieur et laisse la course vers la touche (P10).
- **Sans X*, porteur dans l'axe** (|v_P| ≤ `sortie.demi_largeur_axe`) : K_a = K, le point d'aujourd'hui. Dans l'axe, « l'intérieur » n'a pas de côté.
- K_a remplace K dans : la cible de l'option « cadrer » (R76) ; le point de cadrage de R102 ; le point mesuré par R115, soit K_a(t) calculé sur P(t) ; le point M_J de R119 et R123.
- Motif inchangé : `cadrage`. Aucun tirage, aucune mémoire. X* est relu à chaque pas.
- *Pourquoi la passe la plus dangereuse passe avant l'intérieur.* Le principe individuel 2 dit « fermer prioritairement l'intérieur **quand il est plus dangereux** ». La carte de valeur (R34) dit ce qui est dangereux : une passe vers l'avant qui gagne de la valeur est la menace mesurée. Sans elle, l'intérieur est le côté du but (G2 : « force them wide »). A7 (le latéral qui force vers l'intérieur où un central attend) est un cas d'infériorité numérique, que le lot ne traite pas.
- *Ce qu'il ne faut pas en attendre.* À 2 m du porteur, le décalage latéral ne dépasse pas 1,41 m (angle de 45°) et vaut 0,68 m pour la rotation de 20°. L'effet passe par ce que le porteur décide (passe, conduite, dribble de R47). **Le programme doit dire si le porteur part bien vers l'extérieur** dans S72 `cote`. Sinon la rotation est retirée (règle d'or : pas de réglage sans effet).
- *Comportement réel* : P2, P3, P10. **Sans source** : `sortie.angle_max`, `sortie.angle_interieur`, `sortie.demi_largeur_axe`, se poser exactement sur la ligne, le choix de la menace au plus grand gain.

R121. [É2.6] [AV, point D] **Le couvreur : le premier arrivé derrière le sortant (qui compense).** Hors zone de danger, quand un défenseur désigné D existe, avec sa cible du pas S_D (R76, R120, R102) : C = C(S_D). Parmi les candidats couvreurs de D, le **couvreur** est celui qui a la plus petite durée de course jusqu'à son point (C, ou sa projection C_L pour un membre de la ligne). À égalité, le plus petit numéro. Sa cible devient ce point, **en entier**, motif `couverture`, allure de R28 comme R79. Sans candidat, pas de couvreur.
- R121 **remplace R79** hors zone. Le couvreur de R121 est celui que le lot 1 exclut de ses joueurs, et son corps compte pour R118.
- *Le latéral peut être le couvreur.* Un latéral est un membre de la ligne comme un autre. S'il arrive le premier à la projection, il couvre (S78 `cote`). Aucun poste n'est préféré.
- *Pourquoi la même ligne.* Le central qui sort est couvert par un central ou un latéral qui coulisse (A1). Un défenseur de la ligne ne monte pas couvrir un milieu : il casserait la ligne et le hors-jeu (A9). Sans source précise (point D).
- *Comportement réel* : P4, P5. **Sans source** : le point à `axe.distance_couverture`, le premier arrivé, la course entière, le choix dans la même ligne.

R122. [É2.6] [AV, point F] **La ligne se partage les attaquants (les autres menaces).** Hors zone de danger, ballon en jeu, hors mise en place : les **joueurs de la ligne concernés** sont les membres de la ligne qui décident, sauf le défenseur désigné, le couvreur (R121, ou R79 si R121 est éteinte), un joueur envoyé au ballon (R57), « en anticipation » (R105) ou éliminé (R84). Pour eux, au lieu de R78 :
1. Les **adversaires à prendre** sont les adversaires de champ autres que le porteur qui sont à `marquage.rayon` ou moins de la place visée T (après R77) d'au moins un joueur concerné. Hors-jeu compris.
2. Ils sont rangés par V(D_X) décroissant (carte de R34, D_X comme R120). À égalité, le plus petit numéro.
3. Pour chaque adversaire X, dans cet ordre, les candidats sont les joueurs concernés encore libres qui ont X à `marquage.rayon` ou moins de leur T. X va à celui qui a la plus petite durée de course jusqu'à **son** point de marquage, (u de T ; v de M_X), M_X étant le point de R78. À égalité, le plus petit numéro. Il n'est plus libre.
4. La cible de celui qui reçoit X est celle de R78 pour X : T + k × (M_X − T), en v seulement, avec k = `marquage.part_base` × (1 + s(serrage_marquage)). Motif `marquage`. Ceux qui restent libres visent T.
- Un joueur prend au plus un adversaire, un adversaire est pris par au plus un joueur de la ligne. La hauteur de la ligne et son alignement (R77) ne changent pas.
- *Comportement réel* : P6, P5. **Sans source** : l'ordre par la carte de valeur, le premier arrivé, la portée `marquage.rayon`.

R124. [É2.6] [AV, point K] **Cadrer sans se jeter : le sortant ralentit en approchant (pas trop fort).** Hors zone de danger, pour le défenseur désigné dont la cible du pas vient de l'option « cadrer » ou « presser » (motif `cadrage` ou `pressing`, y compris le point de cadrage de R102), l'allure de 1 de R76 devient :
  **allure = borner(d / `approche.distance` + w_P / m, `approche.allure_min`, 1)**
  où d est sa distance à sa cible du pas, w_P la vitesse du porteur dans la photo et m sa propre vitesse maximale (R7).
- Loin de sa cible (d ≥ `approche.distance`, 6 m), il court à pleine allure, comme aujourd'hui. Plus près, son plafond baisse avec la distance : il arrive au point « en petits pas » (G2). R8 garde son freinage et le pose sur le point.
- Le terme w_P / m l'empêche de lâcher un porteur qui file : son plafond reste au moins égal à la vitesse du porteur, plus ce qu'il faut pour réduire l'écart.
- « Couper » (`coupe_ligne`) n'est pas concerné : le défenseur va sur une ligne de passe, pas sur le porteur. En zone de danger, R98 garde l'allure 1 (point L).
- *Ce que R124 change dans le moteur.* (1) Le sortant met plus de temps à arriver. Le couvreur, la ligne (R125) et les milieux du lot 1 ont plus de temps pour se placer. (2) Il entre plus lentement dans la portée du tacle (R80), qui joue plus tard. (3) Le test de R102, lui, ne change pas : sans couverture, il retarde au point de cadrage.
- *Ce que R124 ne change pas.* Le choix du sortant : R115 le mesure à allure 1 (point 15). L'issue d'un dribble (R47 ne lit pas sa vitesse) : point K.
- *Comportement réel* : P9. **Sans source** : la forme (plafond proportionnel à la distance), `approche.distance`, `approche.allure_min`, le terme de vitesse du porteur.

R125. [É2.6] [AV, point L] **La ligne se resserre derrière le sortant : les latéraux participent.** Hors zone de danger, quand le défenseur désigné D est **membre de la ligne**. Soit v_C le v du point de couverture C = C(S_D) (R121). Les **membres resserrés** sont les membres de la ligne autres que D et que le couvreur, qui décident et ne sont ni envoyés au ballon (R57), ni « en anticipation » (R105), ni éliminés (R84). Leur cible T vient de R122 (ou de R77 et R78 si R122 est éteinte). Le **point d'appui** est v_C (le couvreur s'y trouve, ou y va).
1. On sépare les membres resserrés en deux côtés : v_T > v_C, et v_T < v_C (à v_T = v_C exactement, le côté de v_P ; si v_P = v_C aussi, le côté v > v_C).
2. De chaque côté, on les prend dans l'ordre de |v_T − v_C| croissant (à égalité, le plus petit numéro). Le premier ne peut pas être à plus de `ligne.intervalle_max` de v_C ; chaque suivant à plus de `ligne.intervalle_max` du précédent, sa cible déjà corrigée. Si l'écart est plus grand, son v est ramené à cette distance, vers le point d'appui. En v seulement : la ligne reste alignée (R77).
3. La correction ne fait que **rapprocher** du point d'appui, jamais écarter. Un joueur déjà plus près garde sa cible. Motif `resserrement` (nom à confirmer par la Technique) si la correction a déplacé sa cible.
- R125 passe **après R122** : un latéral qui marquait un ailier près de la touche le lâche s'il est à plus de `ligne.intervalle_max` de son voisin. C'est la lecture « l'axe avant le reste » du principe collectif 1 (section 1). S78 `ailier` le montre.
- Le couvreur suivant (R121, au pas suivant) se mesure sur les positions réelles. Le latéral peut aussi être le couvreur lui-même, quand le central sort de son côté : les autres glissent alors vers lui (S78 `cote`). C'est « prendre le relais ».
- R125 ne joue pas quand le sortant est un milieu, ni sans défenseur désigné. Le resserrement permanent du bloc selon le ballon est le lot 3.
- *Comportement réel* : P11, P5. **Sans source** : `ligne.intervalle_max` (10 m), le point d'appui au v du point de couverture, la correction en chaîne côté par côté.

**Hors du lot, inchangé** : la zone de danger, le ballon mort, la mise en place, l'équipe en possession, le gardien.

## 4. Données

| Nom dans `agents.json` | Valeur de départ | Unité | Ce qu'il règle | Source |
|---|---|---|---|---|
| `sortie.profondeur_ligne` | 5 | mètres | Au cran 3, profondeur maximale du point de rencontre devant la ligne pour un défenseur de la ligne (R123). Très grand : R123 sans effet. Refusée si négative | **Sans source** (point 11) |
| `sortie.angle_max` | 45 | degrés | Écart maximal entre la passe que ferme le sortant et la direction du but (R120). 0 : pas de X* | **Sans source** (point 1) |
| `sortie.angle_interieur` | 20 | degrés | Rotation vers l'intérieur du point de cadrage, sans X*, porteur sur un côté (R120). 0 : K | **Sans source** (point 12) |
| `sortie.demi_largeur_axe` | 9,16 | mètres | En deçà de ce \|v\|, le porteur est « dans l'axe » et le sortant ne tourne pas (R120). Repère choisi : la demi-largeur de la surface de but | **Sans source** (point 12) |
| `approche.distance` | 6 | mètres | Distance à sa cible en deçà de laquelle le sortant ralentit (R124). 0 : allure 1, comme aujourd'hui | **Sans source** (point 13) |
| `approche.allure_min` | 0,3 | part | Allure la plus basse du sortant qui approche (R124). Entre 0 et 1 | **Sans source** (point 13) |
| `ligne.intervalle_max` | 10 | mètres | Écart maximal en largeur entre deux voisins de la ligne pendant la sortie d'un de ses membres (R125). Refusée si 0 ou moins ; très grand : R125 sans effet | **Sans source** (point 14). A15 dit « très près », sans chiffre |

Valeurs réemployées, sans nom nouveau : `defense.distance_cadrage` (2 m), `defense.part_sortie` (0,5), `axe.distance_couverture` (4 m), `marquage.rayon` (8 m), `marquage.distance` (2 m), `marquage.part_base` (0,3), `passe.vitesse_estimee`, `valeur.*` (R34). Aucun attribut lu en plus de R7. Tout est caché au joueur. **Aucun réglage tactique nouveau** : `effort_pressing` règle toujours jusqu'où un joueur va au-devant du porteur, désormais aussi la profondeur des sorties de la ligne (R123) ; `serrage_marquage` règle toujours le marquage de la ligne (R122).

**Compteurs hors journal** (des signaux, jamais des cibles), affichés par `./simu match` sous le titre « Sortir ou tenir (R119 à R125) » :
- (a) désignations où un défenseur de la ligne a été écarté faute de couverture (R119), dont celles qui n'ont retenu personne ;
- (b) pas hors zone avec un porteur et **sans** défenseur désigné : le coût de R119 et R123 ;
- (c) pas où le sortant cadre en angle : sur X*, ou tourné vers l'intérieur ;
- (d) changements de couvreur pour un même sortant ;
- (e) pas où deux membres de la ligne marquent le même adversaire : il doit tomber à 0 avec R122 ;
- (f) désignations où un défenseur de la ligne a été écarté par la profondeur (R123) ;
- (g) profondeur de la sortie : pour chaque sortie d'un membre de la ligne, u du sortant − u_L quand il atteint sa cible (répartition, pas de seuil) ;
- (h) vitesse du sortant au premier pas où il est à 4 m ou moins du porteur (répartition) ;
- (i) pendant la sortie d'un membre de la ligne, le plus grand intervalle en largeur entre deux voisins de la ligne (sortant exclu) ;
- (j) pas où un membre de la ligne a le motif `resserrement`, par poste (central, latéral).

## 5. Interrupteurs (un par règle)

Propriétés de test de `DecisionDesJoueurs` et de `MoteurAgents`, et clés de situation (`regles_allumees`). **Proposition : le lot est codé éteint par défaut**, comme le lot 1. Les noms définitifs sont donnés par la Technique.

| Règle | Propriété | Clé de situation | Éteinte, ce qui se passe |
|---|---|---|---|
| R119 | `AvecSortieCouverte` | `sortie_couverte` | Tout défenseur de la ligne peut sortir sans couverture |
| R120 | `AvecAngleDeSortie` | `angle_de_sortie` | K tout droit vers le centre du but, partout |
| R121 | `AvecCouvreurAuPoint` | `couvreur_au_point` | R79 : le plus proche de la place quittée, la moitié du chemin |
| R122 | `AvecPartageDeLaLigne` | `partage_de_la_ligne` | R78 pour la ligne |
| R123 | `AvecProfondeurDeSortie` | `profondeur_de_sortie` | Un défenseur de la ligne sort jusqu'à son rayon de sortie (8 m au cran 3) |
| R124 | `AvecApprocheFreinee` | `approche_freinee` | Le sortant court à l'allure 1 jusqu'au freinage de R8 |
| R125 | `AvecResserrementDeLaLigne` | `resserrement_de_la_ligne` | Les membres de la ligne autres que le couvreur gardent leur cible |

Les sept sont indépendantes. R119 se calcule même si R121 est éteinte : la couverture testée est celle que R121 donnerait. R125 lit le couvreur en vigueur (R121, ou R79 si R121 est éteinte, avec v_C = v de la place quittée T0).

**Empreintes qui ne doivent pas changer, lot 2 tout éteint :**
- lot 1 éteint : graine 42 `6adb.4c65.52ef`, graine 18 `6902.564c.223a`, graines 1, 43 et 2026 à leurs empreintes du `LISEZMOI`, et toutes les situations existantes (S01 à S70 et leurs variantes) ;
- lot 1 allumé (`--avec-fermeture-des-lignes`) : graine 42 `abde.a9d4.c182`, graine 18 `fdfb.dd82.ccba` (relevées par la Qualité le 16). **Si le lot 1 a été allumé par défaut après ta validation, la Qualité relève les empreintes du nouvel état avant le code du lot 2.**

Lot 2 allumé, les empreintes changent : on les relève, on ne les vise pas.

## 6. Validation comportementale : huit scènes, S71 à S78

Repère de A, qui défend le but en u = 0 ; B attaque vers u = 0. Coordonnées (u ; v). Gardien A1 figé en (1 ; 0). Crans 3 (sauf mention), attributs 50 (vitesse maximale 7 m/s, accélération 4 m/s², freinage 6 m/s²), « tacle » 0 pour A. **Seule la règle de la scène est allumée, sauf mention contraire.** Les nombres sont **calculés à la main sur le premier pas** ; les temps de course sont des estimations. Un programme `calculs/declenchement_pression.py` (à écrire par `design-technique` avant le code) fait foi. Si une scène ne montre pas ce qu'elle annonce, on change la scène avant de coder, jamais le constat.

**S71 « le central tient la ligne faute de couverture » (R119).** B8 porteur figé en (35 ; 0), K = (33 ; 0). Ligne imposée : A2 (28 ; 20), A3 (28 ; 6), A4 (28 ; −6), A5 (28 ; −20). Milieu A6 en (42 ; 0), derrière le porteur. Durée 30 pas.
- Ce qu'on voit : A3 sort et cadre en (33 ; 0) (course de 7,81 m, rang 1 ; égalité avec A4, départagée par le numéro). Il est couvert : A4 atteint sa projection du point de couverture, (28 ; 0), en 6,00 m, avant lui. A6 (rang 2 seulement) ne sort pas.
- Variante `seul` (sans A4) : personne de la ligne ne peut atteindre (28 ; 0) à temps. **A3 tient sa place en (28 ; 6)**, et **A6 sort** au rang 2, par-derrière. C'est A9 à l'image. **[relecture]** A3 ne reste pas en (28 ; 6) : n'étant pas désigné, il suit R79 et se rapproche de la place quittée (vers (28 ; 3)). Le constat devient « A3 reste dans la ligne, en u = 28 ».
- Variante `seul-sans-regle` : A3 sort en (33 ; 0) et laisse un trou de 40 m entre A2 et A5, personne derrière lui. **[relecture]** Par R79, A2 fait la moitié du chemin, jusqu'à (28 ; 13). Le trou fait donc 33 m, et non 40 m. C'est l'image de l'exemple 1 du diagnostic (graine 18, pas 1540).
- *Note* : la profondeur de cette sortie est de 5,00 m, juste à la borne de R123. R123 est éteinte ici. Allumée, elle laisse sortir A3 (borne comprise).

**S72 « l'angle choisit le sortant » (R120).** B6 porteur figé en (55 ; 0), K = (53 ; 0). B10 figé en (38 ; 8), entre les lignes : θ = 25,2°, donc K_a = (53,19 ; 0,85). A6 posté en (50 ; 4,2), du côté de B10 ; A7 posté en (50 ; −4). A4 figé en (30 ; 0). Durée 30 pas.
- Ce qu'on voit : **A6 sort** (4,63 m jusqu'à K_a **[relecture] : 4,62 m**, contre 5,81 m pour A7) et se pose en (53,19 ; 0,85), **sur le trait qui va du ballon au rond 10**, motif `cadrage`.
- Variante `sans-regle` : **A7 sort** (5,00 m jusqu'à K, contre 5,16 m pour A6) et se pose en (53 ; 0). Le programme dit si le passeur lit la ligne vers B10 ouverte.
- Variante `appel` (**l'autre joueur bouge**) : B10 se déplace de (38 ; 8) vers (38 ; 20) à 4 m/s (`du_pas` 1, `au_pas` 31). Tant que θ ≤ 45°, A6 glisse sur le cercle de 2 m. Sur la photo, B10 arrêté, la ligne sort de l'angle quand v dépasse 17 m. En course, elle sort plus tôt : le programme donne le pas. Alors, le porteur étant dans l'axe (v = 0), A6 revient en (53 ; 0), un pas de 1,41 m au plus. **[relecture]** En course, le saut peut aller jusqu'à 1,53 m : K_a(t) suit le porteur prolongé. La sortie de l'angle a lieu vers le pas 9 ; le programme donne le pas exact.
- Variante `deux-menaces` (lot 1 allumé aussi) : B11 figé en (40 ; −10), A8 posté en (45 ; −3). La ligne vers B10 est fermée par le corps de A6 (R118, à confirmer par le programme), donc **A8 ferme B11**.
- **Variante `cote` (nouvelle, rotation vers l'intérieur)** : B6 porteur figé en (55 ; 15), sans B10 ni aucun autre adversaire. |v_P| = 15 > 9,16. K = (53,07 ; 14,47). **K_a = (53,37 ; 13,85)** : A6 (posté en (50 ; 12)) se pose 0,68 m plus près de l'axe que K, entre le porteur et le centre. Lot éteint : (53,07 ; 14,47). **Constat à confirmer par le programme avant le code** : libéré au pas 21 (`puis_libre`), B6 part-il plutôt vers la touche avec la règle, et plutôt vers l'axe sans elle ? Si les deux variantes donnent la même course, la rotation n'a pas d'effet et elle est retirée (point M). **[relecture]** Le décalage vaut 0,69 m, pas 0,68. Le calcul à la main donne deux résultats. Sans la règle, B6 temporise ; il ne part pas « vers l'axe ». Avec la règle, la conduite vers la touche l'emporte de peu (+0,0010 contre −0,0065, donc selon le bruit). Le cadreur est posé à 2 m pile, qui est la borne exclue de R47. Si l'arrondi met A6 sous 2 m, B6 dribble dans les deux variantes, et l'effet disparaît. Proposition : la scène met le « dribble » de B6 à 0. Le programme calcule les deux branches.

**S73 « qui couvre le milieu qui sort » (R121).** A4 figé en (30 ; 0). B8 porteur figé en (45 ; 10). A7 posté en (40 ; 12) : il sort et cadre en K = (43,05 ; 9,57). C = (39,14 ; 8,70). A6 posté en (34 ; 5) ; A8 posté en (40 ; 20). Durée 30 pas. **[relecture]** La ligne doit être imposée (A4 seul) dans S72 et S73. Sinon R22 range A6 dans la ligne, et R119/R121 ne le traitent plus en milieu. La variante `conduite` dure 60 pas.
- Ce qu'on voit : **A6 couvre** (6,34 m **[relecture] : 6,33 m** jusqu'à C, contre 11,33 m pour A8) et se pose **derrière A7, entre lui et le but**, motif `couverture`.
- Variante `sans-regle` (R79) : **A8 couvre** et fait la moitié du chemin vers la place quittée : (40 ; 16), **à côté** de A7.
- Variante `conduite` (**l'autre joueur bouge**) : B8 conduit de (45 ; 10) à (45 ; 20) à 2 m/s (`du_pas` 1, `au_pas` 51). À la fin, K = (43,17 ; 19,19) et C = (39,52 ; 17,56). Si A6 perd la course, A8 reprend la couverture au pas où il arrive le premier. Le programme donne ce pas. Le compteur (d) compte au plus un changement.

**S74 « personne en double dans la ligne » (R122).** B6 porteur figé en (60 ; 0) : personne n'est désigné. B9 figé en (32 ; 0), B10 figé en (33 ; −11). Ligne imposée : A2 (30 ; 20), A3 (30 ; 4), A4 (30 ; −4,5), A5 (30 ; −22). **`serrage_marquage` au cran 5** (k = 0,6). Durée 30 pas.
- Ce qu'on voit : A3 prend B9, en (30 ; 1,6). **A4 prend B10**, en (30 ; −8,02). A5 et A2 restent à leur place.
- Variante `sans-regle` (R78) : A3 et A4 tous deux sur B9. **B10 reste seul**.
- Variante `appel` (**l'autre joueur bouge**) : B9 se déplace de (32 ; 0) vers (32 ; 10) à 2 m/s (`du_pas` 1, `au_pas` 51). Lot allumé : A4 garde B10 tout le temps, A3 suit B9 jusqu'à (30 ; 7,24). Lot éteint : A4 double B9 jusqu'au pas 13 environ. **[relecture]** Durée 60 pas : sinon A3 n'atteint pas (30 ; 7,24), qu'il touche vers le pas 51.

**S75 « ton exemple : l'avant-centre décroche, un milieu attend entre les lignes » (lot 1 et lot 2 entiers).** B9, l'avant-centre, a décroché : porteur en (36 ; 2), **figé 40 pas puis libre**. B10 entre les lignes en (33 ; 12). Ligne imposée : A2 (28 ; 16), A3 (28 ; 5), A4 (28 ; −4), A5 (28 ; −16). Milieux A6 (37 ; 9), A7 (40 ; −6), A8 (44 ; 20), A9 (44 ; −20). Attaquants A10 (55 ; 5), A11 (55 ; −5). K = (34,00 ; 1,89). **Cette scène change avec la révision** : c'est là que se voit le « juste milieu ».
- **Tout allumé.** La sortie de A3 aurait une profondeur de 6,00 m, plus que 5 : **A3 tient** (R123). Le porteur est dans l'axe et B10 hors de l'angle (θ = 76,5°) : K_a = K. **A6, le milieu, sort** (7,72 m, rang 1). Son couvreur est **A7** (12,6 m jusqu'à C = (30,01 ; 1,67), contre 23,1 m pour A8). La ligne reste à quatre en u = 28. A2 garde B10 côté but, par-derrière (R122 : v visé 14,60 **[relecture] : 14,59**). R125 ne joue pas (le sortant est un milieu). **La ligne vers B10 n'a plus de milieu dessus** (A6 est sorti, A8 et A9 sont à plus de 14 m). Au pas 41, **le programme dit si B9 joue B10**, et si A2 arrive à le gêner. **[relecture]** Les décisions du pas 41 dépendent aussi de deux choses. La première : un cadreur posé à 2 m pile ouvre ou non le dribble (borne de R47). La seconde : l'usure de la temporisation (0,011 au pas 41). Le programme calcule les deux branches. Si elles divergent, la scène met le « dribble » de B9 à 0.
- **Variante `sans-profondeur`** (R123 éteinte, le reste allumé) : l'image d'avant la révision. A3 sort et cadre en (34,00 ; 1,89). Il est couvert : A4 atteint (28 ; 1,67) en 5,67 m. A6 reste libre et ferme la ligne vers B10 en (33,87 ; 9,12), motif `ombre`. R125 resserre : A2 de 14,60 à 11,67, A5 de −16 à −8,33. Au pas 41, B9 ne joue pas B10 (à confirmer).
- **Variante `lot-1-seul`** (lot 2 éteint) : le défaut d'avant. R79 choisit A6 comme couvreur, qui descend dans la place de A3 et lâche la ligne vers B10. Au pas 41, B9 joue B10 (à confirmer).
- **Ce que tu regardes** : entre « le central tient et un milieu sort » (tout allumé) et « le central sort, couvert, et le milieu ferme B10 » (`sans-profondeur`), laquelle est le bon juste milieu ? C'est le point J. Si les deux ne montrent aucune différence au pas 41, la scène est revue (B10 déplacé), pas le constat.

**S76 « trop tôt, ou tenu » (R123).** B8 porteur figé en (37 ; 3) : K = (35,01 ; 2,84). Ligne imposée : A2 (28 ; 20), A3 (28 ; 3), A4 (28 ; −1), A5 (28 ; −20). Milieu A6 en (44 ; 0), derrière le porteur. R119 et R123 allumées. Durée 40 pas.
- Ce qu'on voit : la course de A3 jusqu'à K fait 7,01 m (rang 1 sans R123), mais le point est 7,01 m devant la ligne, plus que 5 m : **A3 tient sa place en (28 ; 3)**. A4 non plus (même profondeur ; sa course de 7,99 m le mettait aussi au rang 1). Personne n'est au rang 1. **A6 est désigné au rang 2** (porteur à 7,62 m de lui) et revient sur le porteur par-derrière. La ligne reste entière à u = 28.
- Variante `sans-regle` (R123 éteinte, R119 allumée) : **A3 sort** et cadre en (35,01 ; 2,84), 7 m devant sa ligne. Il est couvert au sens de R119 (A4 à 3,52 m de (28 ; 2,52)). On voit l'espace laissé entre A3 et la ligne : c'est ton « trop tôt ».
- Variante `effort-5` (`effort_pressing` au cran 5, R123 allumée) : la profondeur passe à 7,5 m. **A3 sort** (7,01 ≤ 7,5). A6 est aussi au rang 1 (9,43 m ≤ 12 m), mais A3 arrive plus tôt. Le réglage du joueur garde son effet.
- Variante `il-avance` (**l'autre joueur bouge**) : B8 est figé 20 pas, puis conduit de (37 ; 3) vers (29 ; 3) à 2 m/s (`du_pas` 21, `au_pas` 61). Pas 1 à 21 : comme la scène, A3 tient, A6 presse par-derrière. **Dès le premier pas où la photo porte la vitesse du porteur (pas 22 environ), A3 passe le test** : le porteur prolongé le rencontre vers u ≈ 32,3, à 4,3 m de la ligne (estimation à la main, accélération moyenne ; le programme fait foi). Il est de rang 1, A6 ne l'est pas : le cas (e) désigne A3, qui sort à ce pas. Lot éteint : A3 sort dès le pas 1 et attend le porteur 7 m devant sa ligne pendant 2 s.
  **[relecture] Telle qu'écrite, cette variante ne montre pas ce qu'elle annonce.** Au pas 22, A6 presse déjà le porteur et il est lui aussi de rang 1. Le cas (e) ne s'ouvre que si le désigné n'est pas de rang 1 : A6 garde la sortie, et A3 ne sort pas. **Positions corrigées** : la variante se joue **sans A6**, et elle dure 70 pas. Personne n'est alors désigné jusqu'à ce que A3 passe R123 et R119. Au calcul à la main, cela se produit à une désignation de période, vers le pas 26. A3 rencontre alors le porteur environ 3,2 m devant sa ligne. R119 passe de justesse (A4 en 1,315 s, pour 1,4 s). Le constat est inchangé : A3 attend, puis sort quand le porteur vient à lui. Le programme donne le pas.

**S77 « cadrer sans se jeter » (R124).** La scène S71 (B8 figé en (35 ; 0), A3 sort de (28 ; 6) vers (33 ; 0), 7,81 m), avec R124 seule allumée. Durée 30 pas.
- Ce qu'on voit, lot éteint : A3 accélère jusqu'à environ 6 m/s, puis freine au plus fort sur la fin. **À 2 m de son point (4 m du porteur), il va encore à environ 4,9 m/s** (√(2 × 6 × 2), freinage de R8 ; le programme donne la valeur au pas).
- Lot allumé : même départ. Dès qu'il est à moins de 6 m de son point, son plafond baisse : **à 3 m, au plus 3,5 m/s ; à 2 m, au plus 2,33 m/s ; à 1,8 m et moins, 2,1 m/s** (allure 0,3). **[relecture]** Ce sont des plafonds. Le freinage de R8 prend un pas de retard, donc la vitesse réelle peut les dépasser brièvement. Le constat porte sur la vitesse à 2 m du point, lot éteint contre lot allumé : environ 4,66 m/s éteint (et non 4,9), au pas près. Il arrive plus tard : **le programme donne le pas d'arrivée dans les deux cas**, et l'écart est le temps gagné par la ligne.
- Variante `il-fuit` (**l'autre joueur bouge**) : B8 conduit de (35 ; 0) vers (45 ; 0) à 4 m/s (`du_pas` 11, `au_pas` 36). Le plafond de A3 ne descend pas sous 4 / 7 = 0,57 + d / 6. **A3 ne décroche pas** : le programme donne sa distance au porteur au pas 36, et elle ne doit pas grandir pendant la conduite. Sans le terme w_P / m, il s'arrêterait à environ 3,4 m de son point et le porteur filerait. Ce garde-fou est donc testé ici. **[relecture]** Telle qu'écrite, A6, posté en (42 ; 0), voit le porteur venir à lui. Il passe au rang 1 et prend la sortie vers le pas 12 : A3 n'est plus suivi. **Positions corrigées** : la variante se joue **sans A6**, et elle dure 40 pas. Sans le terme w_P / m, le calcul à la main donne un A3 qui suit à environ 5,4 m. Le porteur ne « file » donc pas. Le constat à garder est « la distance grandit sans le terme et reste stable avec ». Le programme fait foi.
- Variante `sans-couverture` (R124 et R102, comme dans le moteur) : A3 sans partenaire côté but à 8 m retarde au point de cadrage, sans tacler. R124 ne change que sa vitesse d'arrivée. **[relecture]** C'est déjà le cas de la scène : dans S71, personne n'est à 8 m côté but de A3, donc A3 est non couvert au sens de R102. Cette variante n'est pas une scène de plus.

**S78 « les latéraux se resserrent » (R125, avec R119 et R121).** La scène S71 : A3 sort en (33 ; 0), A4 couvre en (28 ; 0), point d'appui v_C = 0. Durée 30 pas.
- Ce qu'on voit, R125 allumée : **A2 rentre de (28 ; 20) à (28 ; 10), A5 de (28 ; −20) à (28 ; −10)**, motif `resserrement`. La ligne derrière A3 : 10 m, 10 m, 10 m d'intervalle. **[relecture]** Il y a deux intervalles de 10 m (A2–A4 et A4–A5), et non trois.
- R125 éteinte : A2 et A5 restent à ±20. Deux intervalles de 20 m de chaque côté du couvreur. C'est ton « les latéraux ne participent pas ».
- Variante `ailier` (R122 aussi) : B7 figé en (30 ; 21), près de la touche. Par R122, A2 le prend (v visé 19,96). Par R125, A2 est ramené à 10 : **il lâche l'ailier, qui se retrouve à 11 m de lui**. R125 éteinte : A2 reste sur B7, à 20 m du couvreur. C'est le choix « l'axe d'abord » (point L) : tu juges à l'œil.
- Variante `cote` (**le latéral couvre**) : B8 porteur figé en (35 ; 12), K = (33,11 ; 11,35). Ligne : A2 (28 ; 17), A3 (28 ; 6), A4 (28 ; −6), A5 (28 ; −20). A3 sort (7,40 m, contre 7,62 m pour A2). C = (29,33 ; 10,05) **[relecture] : (29,32 ; 10,05)**. **Le latéral A2 couvre** : 6,95 m jusqu'à (28 ; 10,05), avant A3 (R119 passe), contre 16,05 m pour A4. R125 : **A4 glisse de −6 à 0,05 et A5 de −20 à −9,95**. Lot éteint (R79, sans R125) : A2 fait la moitié du chemin vers la place de A3, (28 ; 11,5), et A4 reste à −6 : **un trou de 17,5 m dans l'axe**, entre le latéral et le central. (R123 éteinte : la profondeur de cette sortie est de 5,11 m.)
- Variante `conduite` (**l'autre joueur bouge**) : B8 conduit de (35 ; 0) vers (35 ; 10) à 2 m/s (`du_pas` 1, `au_pas` 51). À la fin, K = (33,08 ; 9,45), C = (29,23 ; 8,35). A4, le couvreur, suit la projection de C ; A2 et A5 restent à 10 m au plus de lui. À la fin, A2 vers (28 ; 18,35), A5 vers (28 ; −1,65). **Pendant toute la scène, aucun intervalle de la ligne (A3 exclu) ne dépasse 10 m** (compteur (i)). Le programme dit si le couvreur change en route (compteur (d)). **[relecture]** Durée 60 pas. Au début, la ligne part de ±20 : l'intervalle de 10 m au plus n'est donc vrai que sur les **cibles**, pas sur les positions réelles. Le test (11) se lit sur les cibles ; le compteur (i) mesure les positions réelles.

**Tests de sens du développeur** (en plus des scènes) : (1) lot 2 éteint : empreintes de la section 5 ; (2) S71 à S78 et leurs variantes donnent les constats ci-dessus, aux nombres du programme ; (3) en zone de danger, désignations, couvreur, marquage et allure identiques au lot éteint (S49, S50, S51, S60 inchangées) ; (4) `sortie.angle_max` = 0 et `sortie.angle_interieur` = 0 : mêmes cibles que R120 éteinte ; (5) R119 : aucun membre de la ligne n'est désigné hors zone sans couverture ; (6) R122 : compteur (e) = 0 ; (7) deux photos identiques donnent la même décision ; (8) les deux équipes, sens échangés : mêmes choix en miroir ; (9) R123 : aucun membre de la ligne n'est désigné hors zone avec u(M_J) − u_L au-delà de la profondeur ; `sortie.profondeur_ligne` très grand : identique à R123 éteinte ; (10) R124 : `approche.distance` = 0 : identique à R124 éteinte ; jamais une allure sous `approche.allure_min` ; (11) R125 : pendant la sortie d'un membre de la ligne, aucun intervalle entre voisins (sortant exclu) au-delà de `ligne.intervalle_max` ; aucune cible écartée du point d'appui par R125.

**Les signaux à regarder**, avant (lot 2 éteint) puis après (allumé), graines 42 et 18, lot 1 allumé dans les deux cas. **Aucun n'est une cible.**
1. Sorties sans partenaire côté but à moins de 15 m (36 % et 34 %) : sens attendu, en baisse.
2. Profondeur des sorties de la ligne, compteur (g) : sens attendu, la queue au-delà de 5 m disparaît.
3. Vitesse du sortant à 4 m du porteur, compteur (h) : sens attendu, en baisse.
4. Plus grand intervalle de la ligne pendant une sortie, compteur (i), et part des latéraux dans `resserrement` et `couverture`, compteur (j).
5. Compteur (b) : porteurs laissés sans sortant hors zone. C'est le coût de R119 et R123. S'il monte fort, on va voir à l'écran si le bloc recule ou si le porteur file.
6. Sortant « mieux placé » au sens du diagnostic (52 %) : **à remesurer d'abord avec la mesure de R115** (section 8).
7. Adversaires entre les lignes sans défenseur à 5 m, et lignes depuis le ballon libres (script du lot 1) : à surveiller, R123 peut en libérer (S75).
8. Compteur (e), doublons dans la ligne : 0.
9. Bloc : longueur et largeur (26,1 m sur 42,4 m), garde-fou de la plage réelle (fiche 01, F2).
10. Buts et tirs : lus, jamais visés.

## 7. Ce qui dépend du lot 1, et ce que les lots 3 et 4 reprendront

- **R120 utilise la définition des menaces du lot 1** (R62, D_X, g_X), déjà codée dans `FermerLesLignes.cs`.
- **R118 lit les corps que le lot 2 place** : le sortant (K_a), le couvreur (R121), la ligne (R122, R125). Le lot 2 calcule avant le lot 1.
- **Les joueurs du lot 1 excluent « le couvreur »** : celui de R121 quand elle est allumée (ligne 50 de `FermerLesLignes.cs`, à adapter).
- **R123 renvoie plus souvent la sortie à un milieu** (S75). Ce milieu quitte alors sa ligne de passe : le lot 1 doit la reprendre avec les milieux restants. S75 montre si c'est le cas.
- **Lot 3 (coulissement du bloc)** dépendra de R125 : il généralisera le resserrement à tous les pas, pas seulement pendant une sortie. Son point d'appui (le ballon, sa trajectoire probable) remplacera v_C. `ligne.intervalle_max` y sera repris ou remplacé.
- **Lot 4 (déclencheurs)** dépendra de R123 et R124 : un déclencheur (passe en retrait, contrôle raté) pourra **augmenter la profondeur** permise et **lever le ralentissement**, et « renoncer si les conditions disparaissent » pourra rappeler un sortant entre deux désignations, ce que R123 ne fait qu'à la désignation suivante. Le choix de l'option « presser » (R76) y sera revu : c'est là que se décide « ne pas toujours chercher à reprendre le ballon » au-delà de ce lot.

## 8. Ce qui doit être vu ou confirmé avant de coder

1. **Le lot 1, à l'œil** : fait (11 sur 11).
2. **Les exemples 1 à 3 du diagnostic, rejoués** (`cd jeu && ./simu rejouer --graine 18`, pas 1540 ; `--graine 42`, pas 22733 et 14258). Pour chaque sortie, regarder :
   (i) si le porteur **court vers** le sortant (R115 prolonge le porteur : voulu) ;
   (ii) si le joueur proche est **derrière** le porteur ;
   (iii) si c'est une désignation « faute de mieux » (rang 2) ;
   (iv) **nouveau** : à quelle profondeur devant sa ligne le central va chercher le porteur, et s'il est de rang 1 grâce au rayon de 8 m. C'est la mesure directe de « trop tôt » ;
   (v) sinon, un vrai défaut de R115, à signaler avant de coder ce lot.
3. **Une remesure du signal 3 par `qualite-realisme`**, avec la mesure de R115 (k, porteur prolongé) au lieu de la distance. Dans la même passe, **relever la profondeur des sorties de la ligne** (le futur compteur (g)) sur les graines 42 et 18, lot 2 éteint. C'est l'état « avant » du « trop tôt ».
4. **Le programme `calculs/declenchement_pression.py`**, qui doit confirmer : S72 `cote` (le porteur part-il vers la touche ?), S75 (la décision de B9 au pas 41 dans les trois cas), S76 `il-avance` (le pas de sortie de A3), S77 (les vitesses et les pas d'arrivée), S78 `cote` (A2 couvreur avant A3 arrivé) et `conduite` (les intervalles pas par pas).

## 9. Ce que le joueur voit

Rien de nouveau dans l'éditeur, aucune vérité affichée. `effort_pressing` dit toujours jusqu'où un joueur va au-devant du porteur ; pour les défenseurs de la ligne, il dit aussi jusqu'où ils montent (R123). `serrage_marquage` dit toujours, pour la ligne, à quelle distance elle marque. En visionneuse : le central qui reste dans la ligne quand le porteur est loin, le sortant qui ralentit en arrivant, posé côté intérieur, le couvreur derrière lui, les latéraux qui rentrent (motif `resserrement`).

## 10. Ce que font les clubs adverses

La même règle, pour les deux équipes, sur la même photo (positions, vitesses, hors-jeu, carte de valeur), sans tirage ni information de plus.

## 11. Trois exemples chiffrés

1. **Cas courant (S76)** : porteur arrêté en (37 ; 3), ligne en u = 28. Le central A3 pourrait l'atteindre (7,01 m), mais à 7 m devant sa ligne : il tient. Le milieu A6 presse par-derrière. Aujourd'hui, A3 sort et laisse 7 m dans son dos.
2. **L'autre joueur bouge (S76 `il-avance`)** : le porteur conduit vers la ligne à 2 m/s. Au premier pas où sa vitesse est lue, le point de rencontre passe à environ 4,3 m de la ligne, et A3 sort. Il va chercher le porteur quand celui-ci vient à lui. **[relecture]** Sans A6 (voir S76), A3 sort vers le pas 26 et rencontre le porteur environ 3,2 m devant sa ligne. Le programme fait foi.
3. **Le joueur se trompe (S71 `seul`, `effort_pressing` au cran 5 sur A3)** : rayon de sortie de 12 m et profondeur de 7,5 m, mais A3 ne sort pas plus : sans couvreur, R119 le retient. Le joueur qui croyait « faire presser son central » voit le milieu A6 revenir presser à sa place. Pour que son central sorte, il lui faut un partenaire de ligne proche. Le réglage garde son effet dès qu'il y a une couverture (S76 `effort-5`).

## 12. Cas limites

- **Aucun candidat couvreur** : R119 empêche tout membre de la ligne de sortir hors zone. Compteur (b).
- **M_J ou S_D à moins de `axe.distance_couverture` de G** : C = G. Hors zone, impossible.
- **M_J derrière la ligne** (u(M_J) < u_L, porteur déjà entre la ligne et le but) : la profondeur est négative, R123 laisse sortir. Le cas relève en pratique de la zone de danger ou de R107.
- **X* avec D_X* à moins de dc du porteur** : non retenu ; menace suivante, ou la rotation, ou K.
- **Porteur exactement à |v_P| = `sortie.demi_largeur_axe`** : dans l'axe (borne comprise), pas de rotation.
- **Porteur sur la ligne de touche, P(t) arrêté** : K_a(t) suit P(t) arrêté.
- **Ballon en vol, ballon mort, gardien porteur** : pas de sortant, donc ni R119, R120, R121, R123, R124, R125. R122 joue en vol. Ballon mort et mise en place : R78.
- **Passage de la frontière de zone (25 m)** : les cibles sautent de K_a à K (1,41 m au plus), l'allure de 1 revient, le resserrement cesse. Pas de mélange dans la bande, sans source pour le faire.
- **Va-et-vient du couvreur** : compteur (d), aucune marge sans source.
- **Porteur plus rapide que le sortant** (w_P ≥ m) : l'allure vaut 1, comme aujourd'hui.
- **Ligne de un ou de deux** : R125 n'a rien ou un seul joueur à corriger ; elle joue de même.
- **Réglages hors plage** : `sortie.profondeur_ligne`, `approche.distance` négatifs, `approche.allure_min` hors de [0 ; 1], `ligne.intervalle_max` ≤ 0, `sortie.angle_max` ou `sortie.angle_interieur` négatifs : refusés au chargement, avec un message en français. Angles au-delà de 90 : ramenés à 90. À confirmer par la Technique.

## 13. Critères d'acceptation

Raphaël doit pouvoir constater lui-même :
- `./simu match --graine 42` et `--graine 18`, lot 2 éteint : `Empreinte : 6adb.4c65.52ef` et `6902.564c.223a` ;
- `./simu situation s76 --graine 1`, puis `s76-sans-regle` : dans la première, le rond 3 reste dans la ligne et le rond 6 revient presser ; dans la seconde, le rond 3 sort à 7 m devant ses partenaires. Puis `s76-il-avance` : le rond 3 attend, et sort quand le porteur vient vers lui ;
- `./simu situation s77` et `s77` lot éteint : le rond 3 arrive moins vite sur le porteur (le programme donne sa vitesse à 4 m) ;
- `./simu situation s78` et sa version éteinte : les ronds 2 et 5 (latéraux) rentrent vers l'axe quand le rond 3 sort ; dans `s78-cote`, le rond 2 (latéral) couvre et les ronds 4 et 5 glissent vers lui ;
- `./simu situation s75` et `s75-sans-profondeur` : tu choisis à l'œil le juste milieu (point J) ;
- même démarche pour S71 à S74, avec les constats de la section 6 ;
- sur `./simu rejouer --graine 18` (pas 1540), lot 2 allumé : un défenseur de la ligne ne sort plus loin de sa ligne ni sans quelqu'un derrière lui, et les latéraux se rapprochent quand un central sort ;
- les signaux de la section 6, relevés avant et après, sans seuil.

## 14. Hors périmètre

- La zone de danger : R98 à R101.
- Sortir pendant le vol du ballon (A3, A9) : R57, R104, R105 (point E).
- Le coulissement du bloc entier (lot 3) et les déclencheurs du pressing (lot 4) : section 7.
- L'orientation du corps et une feinte qui punit une approche rapide : le moteur n'a pas ces mécanismes (point K).
- Le rang 2 de R115 : inchangé.
- La perte du coureur côté aveugle (fiche 08, point (c)).
- La montée de toute la ligne derrière le sortant (A2) : non traitée, à cause du hors-jeu.

## 15. Points sans source (pour 2.6)

1. `sortie.angle_max` = 45°.
2. Le sortant se pose exactement sur la ligne de passe.
3. Le point de couverture à `axe.distance_couverture` (4 m) derrière la cible du sortant.
4. R119 : « couvert » si le couvreur arrive au plus tard quand le sortant arrive.
5. R119 et R123 limitées aux membres de la ligne.
6. Le couvreur pris dans la même ligne ; un membre de la ligne mesuré sur sa projection.
7. Le couvreur va au point en entier.
8. Les règles hors zone seulement, sans mélange dans la bande d'entrée.
9. R122 : l'ordre par V(D_X), le premier arrivé, la portée `marquage.rayon`, les hors-jeu gardés.
10. R119 et R123 testées aux seules désignations.
11. R123 : `sortie.profondeur_ligne` = 5 m, mesurée sur le point de rencontre, variant avec `effort_pressing` comme le rayon de sortie.
12. R120 : `sortie.angle_interieur` = 20° et `sortie.demi_largeur_axe` = 9,16 m.
13. R124 : la forme du plafond, `approche.distance` = 6 m, `approche.allure_min` = 0,3, le terme w_P / m.
14. R125 : `ligne.intervalle_max` = 10 m, le point d'appui au v du point de couverture, la correction en chaîne.
15. R124 ne change pas la mesure de R115 (le choix reste fait à allure 1). Raison : la mesure sert à comparer les candidats entre eux, et tous ralentiraient de la même façon à l'arrivée. Conséquence : un sortant arrive plus tard que mesuré, et le test de R119 devient plus favorable au couvreur, pas moins.

**Questions pour `recherche-tactique`** :
(i) Quand deux défenseurs ont accès au porteur, qui sort ? Une règle de fédération (DFB, FFF).
(ii) À quelle distance derrière le presseur, et sous quel angle, se tient le couvreur ?
(iii) Qui couvre un milieu qui presse ? Et un latéral qui sort sur un ailier ?
(iv) Fermer la passe la plus dangereuse (A3), ou orienter vers la touche (G2, A7) : laquelle prime ?
(v) Un central sans couverture : tenir dans la ligne, ou sortir à distance pour retarder ?
(vi) La ligne : partage des attaquants en zone, ou marquage du plus proche ?
(vii) **Nouveau** : jusqu'à quelle distance devant sa ligne un central sort-il sur un receveur entre les lignes ? Un ordre de grandeur de formation ou une mesure en données de suivi.
(viii) **Nouveau** : à quelle vitesse un défenseur arrive-t-il sur le porteur, et à quelle distance commence-t-il à freiner ? Une mesure en données de suivi.
(ix) **Nouveau** : l'intervalle entre un latéral et son central quand le central sort, ou plus généralement dans une ligne de quatre en bloc médian.

## À VALIDER PAR RAPHAËL

A. **Le sortant de la ligne ne sort que couvert (R119).** *Proposition* : sinon il tient la ligne, et un autre sort (ou personne).
B. **Le coût de R119 et R123.** Un porteur entre les lignes peut rester sans sortant plus longtemps (compteur b). Tu le regardes à l'écran avant d'allumer le lot pour le match.
C. **L'angle : la passe la plus dangereuse d'abord, l'intérieur ensuite** (R120). *Autre choix* : toujours l'intérieur, même quand une passe vers l'avant est ouverte de l'autre côté.
D. **Le couvreur pris dans la même ligne que le sortant (R121).**
E. **Sortir pendant le vol du ballon** : hors lot.
F. **R122 retire « le plus proche » de la ligne.** Le premier arrivé, au temps, est permis.
G. **Le lot codé éteint par défaut**, allumé dans les scènes ; tu l'allumes pour le match après S71 à S78.
H. **Ordre de travail** : (1) la remesure et les exemples revus (section 8, points 2 et 3) ; (2) le programme de S71 à S78 ; (3) ton regard sur les scènes calculées, surtout S75 ; (4) le code.
I. **La profondeur de 5 m au cran 3 (R123), et sa variation avec `effort_pressing`** (2,5 m au cran 1, 7,5 m au cran 5). *Autre choix* : une profondeur fixe, `effort_pressing` ne jouant que sur les milieux et les attaquants.
J. **Le juste milieu de S75.** Avec 5 m, ton central ne sort plus sur un avant-centre qui décroche à 8 m devant lui. C'est un milieu qui sort, et le milieu offensif entre les lignes n'est plus fermé que par un défenseur derrière lui. *Proposition* : tu regardes S75 et `S75-sans-profondeur`, et tu choisis. Si tu préfères que le central sorte dans ce cas, la profondeur monte (6 m suffit ici) ou la règle se limite aux sorties non couvertes. Je ne fixe pas la valeur sur cette seule scène.
K. **R124 ne change que le temps, pas le duel.** Le moteur ne punit pas un défenseur qui arrive vite (pas de glissade, la feinte ne lit pas sa vitesse). *Proposition* : garder R124 telle quelle dans ce lot. Si tu veux qu'un défenseur lancé se fasse éliminer plus facilement, c'est un mécanisme de duel nouveau (R47, R83), à sourcer d'abord (question viii).
L. **Les latéraux rentrent quitte à lâcher l'ailier (R125 après R122)**, et le lot ne touche ni l'allure de R98 ni la zone de danger. *Proposition* : l'axe d'abord, comme ton principe collectif 1. *Autre choix* : R125 avant R122, le latéral garde l'ailier et la ligne reste ouverte.
M. **La rotation vers l'intérieur (R120, porteur sur un côté)** n'est gardée que si le programme montre un effet sur la course du porteur (S72 `cote`). Sinon elle est retirée, et l'orientation vers l'extérieur attendra un mécanisme d'orientation du corps.

---

## RELECTURE TECHNIQUE 2026-12-16 (lot 2)

*Relecteur : `design-technique`. Le programme `calculs/declenchement_pression.py` fait foi, mais il n'a **jamais été lancé** : c'est le CEO qui le lance. Les nombres ci-dessous sont calculés à la main et le programme les confirme ou les corrige.*

### VERDICT : à préciser, sans blocage

Les sept règles sont codables. Elles reprennent les mesures existantes : le départ arrêté de R115, la ligne de R22, les menaces et l'ombre du lot 1, R7 et R8. Aucune ne pose de « le plus proche » prédéfini : chaque choix se fait au temps d'accès, puis à la course, puis au numéro. Les interrupteurs et les réglages sont nommés, et l'unité et la borne de chaque réglage sont données. Lot tout éteint, aucun calcul nouveau ne touche aux positions. Les empreintes de la section 5 doivent donc rester identiques, ce que le test (1) vérifie. Le code peut commencer une fois que Game Director a accepté les précisions P1 à P14 et repris S76 `il-avance` et S77 `il-fuit`.

### À préciser (chaque point a une proposition)

- **P1. Où jouent les filtres R119 et R123.** Proposition : un membre de la ligne écarté est traité comme s'il n'était pas de rang 1, à trois endroits : (1) le choix du désigné ; (2) le test « un autre de rang 1 » du cas (e) ; (3) le compteur (a)/(f). Le rang du **désigné en place** n'est pas filtré au cas (e). Sans cette règle, un désigné écarté est remplacé à chaque pas. C'est le point le plus important.
- **P2. R119 et R123 quand R115 est éteinte.** Proposition : la mesure au départ arrêté de R115 est calculée quand même, pour ces deux filtres seulement.
- **P3. u_L** est le u du meneur de la ligne après R23 et R24. Il est lu sur la photo, avant R77.
- **P4. « Atteint à temps » (R119)** : la durée Q du partenaire est ≤ k_J / 10, avec k_J le pas d'accès du sortant (même arrondi que R115).
- **P5. R120 dans la mesure prolongée de R115.** X* et le sens de rotation sont lus sur la photo. D_X* reste fixe. K_a(t) est recalculé sur le porteur prolongé P(t).
- **P6. Sens de la rotation de 20°** : celui qui fait baisser |v| de K_a.
- **P7. `sortie.angle_max` = 0** : aucun X*, même si θ ≤ 0 était possible (comparaison stricte θ < angle_max).
- **P8. Les mesures d'angle.** θ et K_a se lisent depuis le porteur. D_X se lit depuis le ballon, comme au lot 1.
- **P9. « Hors zone »** veut dire distance au but > `axe.distance_danger` (25 m). La valeur 25 elle-même est dans la zone.
- **P10. R121 quand le désigné est en duel (R112)** : on garde R112 et R79, R121 ne joue pas.
- **P11. R121 sans couvreur trouvé** : v_C reste le point d'appui de R125.
- **P12. Compteur (g)** : la profondeur u(M_J) − u_L est mesurée à la désignation, car « quand il atteint sa cible » peut ne jamais arriver. Le compteur (i) se lit sur les positions réelles, le test (11) sur les cibles.
- **P13. Option `./simu match --avec-sortir-ou-tenir`** pour allumer les sept règles dans un match. C'est la même démarche que le lot 1, et la Technique choisit le nom.
- **P14. Deux sens de « couvert ».** R102 dit « partenaire côté but à 8 m », pour choisir entre presser et cadrer. R119 dit « projection du point de couverture atteinte à temps », pour sortir ou non. Les deux restent distincts, et aucun ne remplace l'autre.

### Contradictions et frottements relevés

- **R47, dribble à 2 m pile.** Le cadreur est posé à `defense.distance_cadrage` = 2 m. Or R47 n'ouvre le dribble que **sous** 2 m (borne exclue, `TaclerEtDribbler.cs`). L'arrondi décide donc si le porteur peut dribbler. S72 `cote` et S75 au pas 41 en dépendent. Ce frottement était déjà signalé au point 11 du lot 1. Proposition : dans ces deux scènes, le « dribble » du porteur est mis à 0. Le programme calcule les deux branches.
- **Lot 1, couvreur exclu.** `FermerLesLignes.cs` exclut du lot 1 le couvreur de R79. Avec R121 allumée, c'est le **couvreur de R121** qu'il faut exclure (A6 dans S73, A7 dans S75). Il faut aussi que la fermeture par le corps (R118) lise la cible R120 du sortant (S72 `deux-menaces`).
- **R22, la ligne.** Dans S72 et S73, la situation doit imposer la ligne (A4 seul). Sinon R22 range A6 parmi les défenseurs, et les règles ne le traitent plus en milieu.
- **R78, R79, R101, R102, R106, R107, R114, R115, R116 à R118 et le curseur de pressing** : aucune autre contradiction. `effort_pressing` règle le rayon (R101) et, désormais, la profondeur (R123). La zone de danger reste inchangée (R106, R107, R114).

### Scènes : ce qui change (marqué « [relecture] » en section 6)

S71 `seul` : A3 reste dans la ligne, vers (28 ; 3). S71 `seul-sans-regle` : le trou fait 33 m. S72 : 4,62 m, 0,69 m, un saut de 1,53 m au plus ; pour `cote`, risque de dribble. S73 : 6,33 m et 60 pas. S74 `appel` : 60 pas. S75 : 14,59, et deux branches au pas 41. **S76 `il-avance` : la variante se joue sans A6, sur 70 pas.** S77 : les vitesses sont des plafonds, 4,66 m/s lot éteint. **S77 `il-fuit` : la variante se joue sans A6, sur 40 pas.** S77 `sans-couverture` est la scène elle-même. S78 : deux intervalles, C = (29,32 ; 10,05), et `conduite` sur 60 pas.

### Ce que `tech-moteur-ia` doit coder

1. **Sept interrupteurs**, éteints par défaut, avec les propriétés et les clés de situation de la section 5. Ils sont posés dans `DecisionDesJoueurs` et `MoteurAgents`.
2. **Sept réglages** dans `agents.json`, aux valeurs de la section 4, avec contrôles au chargement. `profondeur_ligne` ≥ 0. Les deux angles sont entre 0 et 90. `demi_largeur_axe` ≥ 0. `approche.distance` ≥ 0. `allure_min` est dans [0 ; 1]. `intervalle_max` > 0.
3. **R119 et R123** : un filtre sur le rang de R115 pour les membres de la ligne hors zone, avec la portée de P1 et le départ arrêté de P2. R123 se règle par `effort_pressing` (facteur du rayon de sortie).
4. **R120** : la cible K_a (X*, sinon la rotation) dans la cible du cadreur et dans la mesure prolongée (P5). Le corps du sortant fermant une ligne (R118) se lit sur K_a.
5. **R121** : le couvreur au premier arrivé sur C, réévalué à chaque pas, avec motif `couverture`. Il remplace R79 quand le sortant est un membre de la ligne ou un milieu (le texte de R121 fait foi). `FermerLesLignes` exclut ce couvreur.
6. **R122** : le marquage de la ligne au premier arrivé, sans doublon, après R78.
7. **R124** : allure = borner(d / `approche.distance` + w_P / m, `allure_min`, 1), avec m = la vitesse maximale du sortant, passée à la course de R7 et R8.
8. **R125** : le resserrement après R122, côté par côté depuis le point d'appui v_C, avec un **motif nouveau `resserrement`** au journal.
9. **Les compteurs (a) à (j)**, sous le titre « Sortir ou tenir (R119 à R125) » de `./simu match`, et l'option de P13.
10. **Les situations S71 à S78** et leurs variantes, avec les corrections ci-dessus, et les tests de sens (1) à (11).
11. **Les empreintes** : lot 2 éteint, elles restent identiques (`6adb.4c65.52ef`, `6902.564c.223a`, lot 1 allumé `abde.a9d4.c182` / `fdfb.dd82.ccba`). Si le lot 1 est désormais allumé par défaut, la Qualité relève d'abord les empreintes du nouvel état.

### Ajouts au modèle de données

Ils sont reportés dans `specs/modele-de-donnees.md` (section 7) : le motif `resserrement`, les sept réglages `sortie.*`, `approche.*` et `ligne.intervalle_max`, et les sept clés de situation.
