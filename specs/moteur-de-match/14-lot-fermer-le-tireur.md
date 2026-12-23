# Lot 14 « fermer le tireur » : la défense se place où la passe arrive, le premier arrivé sort dès la frappe, les milieux reviennent en courant (R198 à R201)

SOURCE : `memoire/seances/2026-12-22-audit-3/qualite-realisme.md` (C5) ; `calculs/mesures_lot_13/M2-base.txt` ; `recherche/tactique/04-proteger-l-axe.md` (G1, G2, G4, G6, G7, G8), `05-jeu-de-tete-tacle-compensation.md` (T1, C1, C3), `08-comportements-defense-attaque.md` (A3, A9, A20 à A22), `09-principes-de-raphael-defense.md` ; `recherche/statistiques/05-table-de-reference-du-moteur.md` ; chapitres 6 (curseur `rigueur_replacement`) et 7 du doc (« Duels et défense ») ; code lu : `ProtegerLAxe.cs`, `PresserSurLaPasse.cs`, `CorrectionsDuDiagnostic.cs`, `DefenseCollective.cs`, `SortirOuTenir.cs`, `CompenserUnPartenaireDepasse.cs`, `DecisionDesJoueurs.cs`, `ModeleDuTir.cs`, `TirEtGardien.cs`. Règles voisines : specs 01 (R28, R35, R51, R55, R75, R97 à R101, R107), 04 (R126), 05 (R132, R133), 07 (R149 à R156), 08 (R160), 13 (R193).

CE QUE LE JOUEUR CHERCHE À FAIRE : que l'attaquant qui reçoit près de son but trouve un défenseur sur lui et un autre entre lui et le but, au lieu de frapper seul.

Écrit le 2026-12-22 par `design-tactique`. Spécification seulement : rien n'est codé ni mesuré. **Aucun chiffre n'est visé.** Les nombres des scènes sont faits à la main ; le code fait foi au dernier chiffre.

## En bref, pour Raphaël

| Ce qu'on a vu | Règle | En une phrase |
|---|---|---|
| Pendant la passe, la défense protège la ligne entre le **ballon** et le but ; à l'arrivée, le tireur est ailleurs | **R198** | Près du but, elle se place pour l'endroit où la passe arrive. |
| Souvent, personne ne sort sur le receveur avant qu'il ait le ballon, 0,2 s avant son tir | **R199** | Près du but, le premier qui peut arriver sort dès que la passe part, même s'il arrivera un peu tard. |
| Un défenseur dans le dos gêne le tireur autant qu'un défenseur devant lui | **R200** | Seul un défenseur placé devant le tireur gêne sa visée. |
| Un milieu dépassé par le ballon revient en trottinant | **R201** | Dépassé dans son camp, il revient en courant, plus ou moins selon ton réglage de replacement. |

Quatre interrupteurs éteints par défaut, une option `--avec-lot-14`, **aucune valeur nouvelle**. **Pas de règle pour le bloc du tir** : quand un défenseur est sur la trajectoire, le moteur contre déjà autant que le réel (section 1, point 5). Ce qui manque, c'est qu'il y soit.

## 1. Diagnostic : pourquoi le tireur est si peu gêné

Mesures de l'audit 3 (310 tirs, **avant les lots 12 et 13** ; la distance et l'axe n'ont pas été remesurés depuis) : 76 % des tirs sans défenseur dans l'axe, défenseur le plus proche à 4,9 m, 78 % des tirs dans les 0,3 s après la réception, 3,6 défenseurs pourtant plus près du but que le tireur. Causes **lues dans le code** ; leur poids n'est pas mesuré (étape 1 de la section 7).

1. **La défense vise la ligne du passeur (R198).** `Zone()` lit la position du ballon en vol. La zone de danger (R97), le resserrement (R99), les fermeurs (R100) et le couvreur (R101) s'alignent donc sur la droite « ballon d'aujourd'hui–but ». Sur une passe en travers de 12,6 m, le point du couvreur se trouve à 10 m de sa bonne place (S147). Le lot 13 a corrigé ce même défaut chez le gardien (R193).
2. **Personne ne sort pendant le vol (R199).** R126 ne retient qu'un défenseur « à temps » et dans son rayon. Sinon, personne. R160 (« quelqu'un doit sortir ») ne joue que ballon **tenu** : il naît à la réception, 0,2 s avant le tir. Et sans désigné, R101 ne donne **aucun couvreur** : les deux défauts s'ajoutent.
3. **Le marqueur ne ferme pas en profondeur.** Un preneur membre de la ligne (R149) ne bouge qu'en largeur. C'est voulu (il ne quitte pas la ligne) : c'est au désigné de sortir, donc à R199.
4. **Les dépassés trottinent (R201).** R107 fait courir la ligne ; un milieu sans rôle garde l'allure de R28, 0,7 au cran 3.
5. **Le bloc du tir n'est pas en cause.** Avec un défenseur dans l'axe, 39 % des tirs sont contrés (audit 3, 67 tirs) ; le réel donne 42 % quand le passage est encombré (A20 ; définitions différentes, donc un ordre de grandeur). Le cercle de R55 (0,5 m) couvre à 2 m du tireur un angle de 14,5° de chaque côté, presque tout le but vu de 12 m (17°). L'agrandir ferait un mur.
6. **Se jeter après la frappe ne servirait à rien** : un tir de 23 m/s met 0,52 s pour 12 m ; la réaction réglée dans le moteur est de 0,7 s. Un défenseur bloque parce qu'il est déjà là. Se jeter **avant** la frappe demanderait un armé de frappe, que le moteur n'a pas (section 9).
7. **Le délai de réaction n'est pas en cause** : les cibles de placement n'en ont aucun.
8. **La pression n'agit que par le facteur E et par le pied (R132)**, sans regarder de quel côté est l'adversaire (R200). À plus de 4 m elle est nulle : c'est le cas du défenseur moyen de l'audit. « Dos au but » n'existe pas : pas d'orientation du corps.

**Limite à connaître.** Pendant une passe de 1,1 s et les 0,2 s du contrôle, un défenseur parti de l'arrêt fait environ 3 m. Le lot rapproche les défenseurs ; il ne peut pas rattraper une ligne mal placée avant la passe.

## 2. Comportements réels reproduits

| N° | Comportement réel | Source, fiabilité | Règle |
|---|---|---|---|
| F1 | Le bloc se déplace et le défenseur sort pendant que le ballon voyage. | Fiche 08 (A3, A9) : **M**, aucune mesure | R198, R199 |
| F2 | Les défenseurs restent entre l'attaquant et le but. Dans le dernier tiers : « marking, covering and defending the goal ». | G1, G4 : **M**, formation | R198 |
| F3 | Un corps dans le triangle tireur–poteaux. | Déduction de la fiche 04 (G2 : empêcher le tir ; G6) : **f**, probable, non écrite comme règle | R198 |
| F4 | Le plus proche vient fermer l'espace (« the nearest defender needs to get across and close down the space »). Le dernier défenseur « simply has to make a challenge ». | G1, T1 : **M** | R199 |
| F5 | La pression de face réduit le but, la pression de dos presque pas. | A21, A22 : **M** pour le sens (conclusions sans tableaux) ; ampleur **sans source** (L14-3) | R200 |
| F6 | Dépassés, les joueurs « sprint back to mark, cover and defend their goal » ; un milieu revient presser. | C1, C3 : **f à M** | R201 |

## 3. Les règles

**Notations.** Repère de l'équipe E qui défend, comme R97 : (u ; v), u = distance à sa ligne de but, G = (0 ; 0), poteaux en v = ±3,66. **Passe attendue** : `LaPasseAttendue` (spec 04) : passe au sol de l'autre équipe vers un joueur de champ R, point de rencontre W, k_W pas restants, R\* = R posé en W à vitesse nulle. Elle se calcule même si R126 est éteinte. **Près du but** : u ≤ 16,5 + `ligne.ecart_recul` (24,5 m), le seuil de R160.

R198. **La défense se place où la passe arrive.** Allumée : s'il y a une passe attendue pour E et que |WG| ≤ `axe.distance_danger` (25 m), les règles de placement de E lisent **W** au lieu du ballon :
1. la zone de danger, `Zone()` : EnZone, g, h, (Ub ; Vb) et dB, donc R99, le point K de R101, le segment de R100, le plancher de la ligne. Tous ceux qui appellent `Zone()` suivent : R119, R120 et R123 ne jouent plus pour une passe qui arrive en zone, comme pour un porteur en zone ;
2. le ballon du bloc (R21, R99 par R150) : `BallonQuiGlisse` rend W, même si R150 est éteinte, dans les cibles du pas comme dans `UDeLaLigne` (`SortirOuTenir.cs`) ;
3. le recul de la ligne (R151) : R\* est lu comme le porteur, libre ou non selon la distance à W des joueurs de E à leur place réelle. Aujourd'hui la ligne remonte à u_M pendant le vol, puis redescend ;
4. les menaces (R149, et les preneurs du 14 si R149 est éteinte) : le temps du ballon part de W, et **R n'est plus à garder si un désigné sort sur lui** : il est déjà pris. Le passeur, lui, est une menace comme aujourd'hui.
- W est à plus de 25 m du but (passe en retrait hors de la zone) : rien ne change, on lit le ballon.
- Passe déviée, coupée ou contrôlée : plus de passe attendue, on relit le ballon au pas suivant.
- Ne changent pas : le gardien (R193), R57 et R104, R107 (sauf R201, 4), l'équipe qui a le ballon, les passes lobées et les centres (pas de W).
- Personne ne perd de temps de réaction, comme dans toute cible de la Décision. **Sans source** : L14-1.
- Éteinte : la position du ballon.

R199. **Près du but, le premier arrivé sort dès la frappe.** Allumée (sans effet sans R126) et W près du but : dans `ChoixEnVol`, le choix de R126, 2 est remplacé.
1. **Candidats** : les joueurs de E qui peuvent être désignés (R75), **non dépassés** par R\* (R106), dont la mesure de R115 sur R\* aboutit. Ni « à temps », ni rayon de sortie, ni R119, ni R123 : les conditions du rang 3 de R160.
2. **Choix** : le plus petit k ; à égalité, la plus courte course, puis le plus petit numéro. Ce n'est plus « le plus haut » de R126 : si près du but, garder la ligne entière compte moins que fermer (F4).
3. **Aucun candidat** : le choix de R126, inchangé (ses dépassés qui reviennent, sinon personne).
4. **Garder** : le désigné reste jusqu'à la réception, sauf s'il ne peut plus être désigné (cas (c)), ou s'il devient dépassé par R\* alors qu'un non-dépassé existe. Il n'est jamais relevé parce qu'un autre arriverait un peu plus tôt : pas d'allers-retours.
5. **Option** : s'il est retenu au sens de R126 (à temps, à portée), R127 joue. Sinon « cadrer », drapeau « ferme » : il vise K\*, côté but, jamais le ballon. Un signal de R127 lu ensuite peut le faire presser, comme aujourd'hui.
6. À la réception, la désignation continue (spec 04, R126, 6) ; R102, R152 et R160 jouent comme avant.
- R156 (la défense projetée du porteur) passe par la même fonction : le porteur adverse prévoit donc cette sortie. Rien à recopier.
- *Tension avec R126* : « une sortie tardive est pire que pas de sortie » (A3, A9). Cette source parle de laisser un espace **derrière** soi. Près du but, R160 a déjà tranché qu'un porteur libre est fermé ; R199 applique la même lecture une seconde plus tôt. **Sans source** : L14-2 (le seuil de 24,5 m et l'ordre « premier arrivé »).
- Éteinte : R126.

R200. **On gêne le tireur de face.** Allumée, dans `ModeleDuTir`, donc pour la frappe réelle **et** pour la chance estimée par le porteur (R133). Pour l'attribut `tir` seulement :
1. chaque adversaire de champ J, à la distance d ≤ `pression.rayon` du tireur T, compte pour (1 − d / `pression.rayon`) × max(0 ; cos φ), φ étant l'angle entre T→centre du but visé et T→J. Somme plafonnée à 1, comme R35. d = 0 : cos φ = 1 ;
2. le pied (R132) : l'adversaire le plus proche se cherche seulement parmi ceux qui sont devant (cos φ > 0) ;
3. les deux lectures du pied (`PiedDuTir` et `PiedDuTirDeLaScene`) et `FacteurDErreur` appellent le même filtre.
- Les passes, les contrôles, la décision du porteur sous pression (R35) et le compteur de pression ne changent pas.
- **Sans source** : L14-3 (la forme en cosinus : 1 de face, 0 de côté et de dos).
- Éteinte : R35 et R132 telles quelles.

R201. **Les dépassés reviennent en courant.** Allumée (sans effet si R107 est éteinte). Pour un joueur de champ de E **hors de la ligne**, E sans ballon, ballon en jeu, hors mise en place :
1. il décide et il est libre : les conditions de R107 (ni éliminé, ni envoyé au ballon, ni en anticipation, ni désigné, ni en retour de R103) ;
2. le ballon est dans la moitié de terrain de E ;
3. son u réel est plus grand que celui du ballon, et le u de sa cible finale est inférieur ou égal à celui du ballon (la condition de R107 : sa place est derrière le ballon) ;
4. le ballon lu est W si R198 joue ; la condition 2 lit le même ;
5. **effet** : son allure devient min(1 ; allure de R28 + (1 − `placement.allure_base`)), si elle est plus grande que celle qu'il a. Cible et motif inchangés.

| Cran de `rigueur_replacement` | Aujourd'hui (R28) | Avec R201 |
|---|---|---|
| 1 | 0,40 | 0,70 |
| 2 | 0,55 | 0,85 |
| 3 | 0,70 | 1 |
| 4 | 0,85 | 1 |
| 5 | 1 | 1 |

- Un attaquant que ta tactique laisse devant ne revient pas : sa place est plus haute que le ballon.
- **Sans source** : L14-4 (la moitié de terrain, et l'écart entre crans). Entre 3 et 5 le curseur n'a plus d'effet **sur ce cas** ; il garde le sien partout ailleurs.
- Éteinte : R28.

**Ordre à chaque pas** : ballon lu (R198), désignation (R126 avec R199), placement (R21 à R101, R149 à R154), allure (R97, R151, R103, R107, puis R201), désigné. Au tir : R200. **Hasard** : aucun tirage ajouté ni retiré. **Mémoire** : aucune, sauf la désignation déjà en place. **Miroir** : tout est écrit dans le repère de l'équipe qui défend.

## 4. Données

**Aucune valeur nouvelle, aucun attribut nouveau, aucun réglage tactique nouveau.** Réemployées : `axe.distance_danger`, `ligne.ecart_recul`, `pression.rayon`, `placement.allure_base`. Tout est caché au joueur, sauf `rigueur_replacement`, qu'il règle déjà.

| Règle | Propriété | Clé `regles_allumees` | Exige (sinon sans effet) | Agent |
|---|---|---|---|---|
| R198 | `AvecDefenseQuiLitLArrivee` | `defense_lit_l_arrivee` | R97 (`axe.distance_danger` > 0) | `tech-moteur-ia` |
| R199 | `AvecFermetureDesLaFrappe` | `fermeture_des_la_frappe` | R126 | `tech-moteur-ia` |
| R200 | `AvecPressionDeFace` | `pression_de_face` | — | `tech-moteur-physique` (`ModeleDuTir`) |
| R201 | `AvecRetourDefensif` | `retour_defensif` | R107 | `tech-moteur-ia` |

Un record `InterrupteursDuLot14`, sur le modèle de `InterrupteursDuLot13`.

**Option** `--avec-lot-14` : les quatre. Refusée sans les dix options `--avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic --avec-valeur-de-la-possession --avec-contacts-et-duels --avec-jeu-ouvert --avec-lot-12 --avec-lot-13`, avec la commande entière dans le message. `match`, `rejouer` et `lot --differencie` l'acceptent ; un test le vérifie. Le programme `mesure_valeur_de_la_possession` accepte chaque règle séparément (`+198` … `-201`, `l14` pour les quatre).

## 5. Compteurs et auto-évaluation

Hors journal, bloc « Lot 14 (R198 à R201) ». **Comptés aussi lot éteint** : ils mesurent d'abord les causes de la section 1. Au pas de chaque frappe, par bande de distance (0-6, 6-12, 12-18, 18-25, 25 m et plus) :
- (a) distance du défenseur de champ le plus proche, et du plus proche **devant** le tireur ; part à 2 m et à 4 m ou moins ;
- (b) défenseurs de champ dans le triangle tireur–poteaux (0, 1, 2 et plus) ; pour chaque cas : tirs, buts, contrés ;
- (c) délai entre réception et tir ; pour les tirs à 0,3 s ou moins : y avait-il un désigné pendant le vol ? sinon, pourquoi (pas à temps, hors du rayon, écarté par R119 ou R123, dépassé) ? et un couvreur ?
- (d) pression lue par le tir, avec R35 et avec R200.

Pendant le jeu :
- (e) à l'arrivée d'une passe près du but : distance du désigné à K\*, du couvreur à K, part où un corps est dans le triangle vu de W ;
- (f) R199 : désignations faites, dont celles que R126 aurait refusées ; changements de désigné pendant un vol ;
- (g) R201 : joueurs-pas ; milieux et attaquants de E plus près du but que le ballon à la frappe.

**Contrôle du comportement, par oui ou non** (c'est lui qui dit si le lot fait ce qu'il annonce) : le défenseur le plus proche est-il plus près du tireur à la frappe ? y a-t-il plus souvent un corps dans le triangle ? les milieux sont-ils plus nombreux derrière le ballon ?

**Après coup, contre la table 05 ; on compare, on ne règle rien.** « Lot 13 » : `base`, graines 3 à 12.

| Mesure | Réel | Lot 13 | Si l'écart reste, chercher dans |
|---|---|---|---|
| L4 buts par tir dans la surface | 14,7 % | 51,0 % [46,6 ; 55,4] | (b), puis la dispersion |
| L4 buts par tir hors surface | 4,2 % | 18,2 % [13,4 ; 24,1] | (a), puis la dispersion |
| L3 buts par équipe | 1,2 à 1,5 | 14,25 ± 1,11 | (a), (b), puis le nombre de tirs |
| L2 part cadrée | 35 à 41 % | 73,0 % | dispersion ballon vivant ; pas ce lot |
| L1 tirs par équipe | 11,5 à 14 | 34,30 ± 2,04 | valeur des passes ; pas ce lot |
| L27 tirs sous pression | environ 65 % (définition du fournisseur) | non relevé | (a), (d) |
| L32 tirs contrés, toutes zones | sans source | 10,8 % [8,7 ; 13,3] | (b) |
| L28 distance moyenne des tirs | 13,6 à 16,1 m | 14,7 m | un tir repoussé plus loin est normal |
| L20 fautes par équipe | 10,7 à 13 | 9,3 | (f) : engagements tardifs |
| L11 réussite des passes | 77 à 86 % | non relevé | à ne pas casser |

Repère de l'étude A20, à lire avec prudence : 4 % de buts et 42 % de contrés quand le passage est encombré, 15 % de buts quand le tireur n'est pas pressé.

**À annoncer avant de coder** :
- **Ce lot ne ramènera pas seul la conversion au réel.** L'audit donnait encore 15 % de buts avec un défenseur dans l'axe, contre 4 % en A20 : l'autre part vient des 73 % de tirs cadrés.
- **R200 seule peut faire monter les buts** : elle retire la gêne d'un défenseur de dos. C'est attendu, et ce n'est pas une raison de l'éteindre.
- **R199 ouvre un trou.** Un central qui sort laisse un partenaire : des tirs peuvent partir de la passe suivante. À lire dans (c) et dans la part des tirs de 6 à 12 m.
- **Le porteur prévoit mieux d'être fermé** (R156) : il peut tirer plus tôt, de plus loin, ou passer moins vers la surface.

## 6. Validation : situations S147 à S152

Repère du but gardé. A défend, B attaque. Attributs 50 : 7 m/s, 4 m/s², départ arrêté t = √(2x / 4). Crans 3. Toutes les règles d'avant allumées ; chaque scène a sa variante `sans-regle`. **Si une scène ne montre pas ce qu'elle annonce, on change ses positions, jamais le constat ni une valeur.**

**Décor commun à S147 et S148.** B7 en (20 ; −12) passe au sol vers (16 ; 0), partenaire 10, erreur nulle, puis il est figé. B10, **libre**, posté en (15 ; 2,8), vient au ballon : c'est l'autre joueur qui bouge. Rencontre vers W = (16 ; 0), 12,6 m, environ 11 pas ; il peut tirer 2 pas plus tard. K\* = (14 ; 0). Un défenseur parti au pas 2 fait environ 2,9 m avant ce tir. Les autres joueurs sont figés, à plus de 30 m. A4 est libre, posté en (11 ; −4) ; A5 est libre ; tous deux membres de la ligne.

**S147 « le couvreur va où la passe arrive » (R198).** A5 posté en (13 ; 2,5) : K\* à 2,7 m, 12 pas pour une limite de 13 : R126 le retient déjà. A4 est le couvreur.

| Point K du couvreur | Allumée (W) | `sans-regle` (ballon au départ) |
|---|---|---|
| dB | 16 m | 23,3 m |
| K | **(10 ; 0)** | (14,9 ; −8,9) |
| Course de A4 jusqu'à K | 4,1 m | 6,3 m, en s'éloignant de l'axe |
| A4 au moment du tir | vers (10,3 ; −1,2) | vers (12,8 ; −6,3) au plus loin, sur le retour |
| Demi-largeur du triangle à sa hauteur | 1,3 m : **dedans** | 0,7 m : dehors |

- `coupee` : A6 intercepte : la défense relit le vrai ballon au pas suivant.
- `en-retrait` : la passe va de (18 ; −6) à (30 ; 0) : W est à plus de 25 m, même empreinte allumée et `sans-regle`.

**S148 « personne n'est à temps, quelqu'un sort » (R199).** Même décor, A5 posté en (13 ; 4,5) : K\* à 4,6 m, 16 pas pour une limite de 13.
- Allumée : A5 est désigné au pas 2 (A4 est à 5 m de K\*, il arrive après), motif `cadrage` ; A4 devient couvreur. Au tir, A5 est vers (13,6 ; 1,7), à **2,9 m** de B10, devant lui.
- `sans-regle` : aucun désigné ni couvreur pendant le vol ; A5 ne fait que glisser en largeur, il est à environ 4,5 m au tir : pression nulle.
- `loin-du-but` : la même scène décalée de 14 m (W en (30 ; 0)) : R199 ne joue pas, personne ne sort en vol.
- `depasse` : A5 posté en (18 ; 1) : dépassé par R\* (18 > 16 + 1) ; c'est A4 qui sort, bien qu'il arrive plus tard.

**S149 « l'autre s'échappe » (R198 et R199 ensemble).** S148, mais B10 n'attend pas : il court déjà vers (16 ; 6) à 5 m/s quand la passe part vers ce point. Allumées : W se relit à chaque pas, A5 le suit **sans que le désigné change** (compteur (f) = 0), le couvreur reste sur la droite W–but. `sans-regle` : la défense vise encore la droite du ballon.

**S150 « de face, de dos » (R200).** Test direct de `ModeleDuTir`. Tireur en (14 ; 0), technique du tir 50, à l'arrêt ; un seul adversaire, à 2 m.

| Place de l'adversaire | Pression, allumée | E, allumée | E, `sans-regle` |
|---|---|---|---|
| devant, sur la ligne du but | 0,50 | 1,50 | 1,50 |
| à 45° devant | 0,35 | 1,35 | 1,50 |
| de côté (90°) | 0 | 1,00 | 1,50 |
| derrière | 0 | 1,00 | 1,50 |

- Derrière et du côté du pied fort : pied fort (allumée), pied faible (`sans-regle`).
- Une passe frappée dans les mêmes places : même erreur dans les deux cas.

**S151 « le milieu revient » (R201 ; l'autre bouge).** B10, déplacé avec le ballon, avance de (22 ; 3) à (18 ; 3) à 2 m/s. A8, milieu, est en (30 ; −6), sa place est en (16 ; −5), à 14 m (sous les 15 m où R28 fait déjà courir).
- Allumée, cran 3 : 7 m/s ; environ 2,9 s de course. `sans-regle` : 4,9 m/s ; environ 3,5 s.
- `cran-1` : 4,9 m/s (contre 2,8 sans la règle). `cran-5` : 7 m/s dans les deux cas.
- `reste-devant` : sa place est en (35 ; 0) : il ne court pas. `camp-adverse` : même scène, ballon à plus de 52,5 m : R201 ne joue pas.
- Si une règle de zone lui donne un rôle, il court déjà : le placer hors de portée des rôles.

**S152 « les scènes d'avant tiennent »** : S50, S79, S85 à S87, S95 à S102, S105, S126 à S129, S140 à S142 rejouées avec le lot. Un constat perdu est expliqué par ablation avant tout code de plus.

**Tests de sens** :
1. Tout éteint : les empreintes du LISEZMOI du jour, au bit près, pour chaque groupe d'options ; les dix options jusqu'au lot 13 : `f3cb.04d7.0807` (graine 42), `19a1.4cf0.60ef` (graine 18). S01 à S146 inchangées. Aucun test affaibli.
2. Chaque interrupteur seul ne change que ce qu'il nomme ; sans la règle exigée, aucune différence.
3. R198 : sans passe attendue, ou W à plus de 25 m, mêmes cibles au bit près. Avec, les cibles sont celles d'une photo où le ballon serait en W, hors désignation.
4. R199 : jamais un dépassé si un non-dépassé est mesurable ; jamais de tacle en vol ; W à plus de 24,5 m : le choix de R126 au bit près.
5. R200 : la pression du tir n'est jamais plus grande qu'avec R35 ; test exact des 196 nœuds : la Décision et la Physique donnent le même E et le même pied ; mêmes sommes avec et sans réductions.
6. R201 : l'allure ne baisse jamais ; un cran plus haut n'est jamais plus lent ; un membre de la ligne n'est jamais touché.
7. Miroir gauche-droite et miroir des deux équipes ; deux photos identiques, même match.

## 7. Ordre de travail et critères de fin

1. **Les compteurs d'abord, lot éteint** (`base`, graines 3 à 12) : ils donnent les causes de la section 1 sur le moteur d'aujourd'hui. Si la plupart des tirs pris à 0,3 s ou moins avaient déjà un désigné pendant le vol et un couvreur sur la ligne W–but, le diagnostic est faux : s'arrêter et le dire avant de coder les règles.
2. **Code** : R200 (`tech-moteur-physique`), puis R198, R199, R201 (`tech-moteur-ia`). `Zone()` a quatorze appels : ils passent tous par la même lecture, aucun ne choisit la sienne.
3. **Mesure cumulée**, `base` graines 3 à 12 et `differencie` graines 1 à 20 : L0 = tout jusqu'au lot 13 ; L1 = + R198 ; L2 = + R199 ; L3 = + R200 ; L4 = + R201. Puis L4 sans chacune.
4. **Textes** dans la même tâche : en-têtes de `ProtegerLAxe.cs`, `PresserSurLaPasse.cs`, `CompenserUnPartenaireDepasse.cs`, `ModeleDuTir.cs`, LISEZMOI ; `specs/modele-de-donnees.md` (quatre clés) par `design-technique`.

**Fini quand** : `cd jeu && ./simu verifier` est vert en entier ; S147 à S152 montrent leurs constats ; L0 à L4 sont au LISEZMOI avec leurs intervalles à 95 % ; le contrôleur de réalisme répond par oui ou non, sur deux matchs, aux trois questions de la section 5 ; chaque écart qui reste a une cause nommée.

## 8. Ce que le joueur voit, ce que font les clubs adverses, exemples, cas limites

**Ce que le joueur voit.** Aucun réglage nouveau, aucune vérité affichée. En visionneuse : quand une passe part vers l'entrée de la surface, un défenseur se détache vers le receveur, un autre glisse derrière lui sur la ligne du but, les milieux dépassés reviennent en courant.

**Les clubs adverses** suivent les mêmes règles sur la même photo.

**Trois exemples.**
1. *Cas courant (S147)* : une passe de 12,6 m en travers. Hier, le couvreur allait vers le passeur. Demain, il est entre le tireur et le but quand la frappe part.
2. *Cas limite (S148)* : personne ne peut arriver à temps. A5 sort quand même et finit à 2,9 m : il gêne, sans bloquer.
3. *Le joueur se trompe* : il met `rigueur_replacement` au cran 1 à ses milieux. Dépassés, ils reviennent à 4,9 m/s au lieu de 7, et sa défense reste seule plus longtemps.

**Cas limites.**
- W sur la ligne de but ou presque : K\* = G, comme R75.
- Tous les défenseurs dépassés : R126 choisit parmi ceux qui reviennent ; R107 et R201 font courir les autres.
- Passe qui n'atteint jamais son receveur : W est le point que rend `LaPasseAttendue`.
- Le désigné est aussi envoyé au ballon par R57 : il n'est plus désignable, cas (c), le suivant sort.
- Receveur en position de hors-jeu : fermé quand même.
- Contre-attaque, un seul défenseur derrière le ballon : il est désigné, personne ne couvre ; R102 le traite comme dernier défenseur.
- Conduite (20 % des tirs) : ni R198 ni R199 ne jouent, le ballon est tenu ; R150, R152 et R160 restent seules.

## 9. Hors périmètre, et pourquoi

- **Portée de bloc plus grande, défenseur qui se jette** : section 1, points 5 et 6. Il faudrait un armé de frappe et une source (question 1).
- **Un marqueur qui lâche son homme pour couvrir l'axe** : contraire à la décision de Raphaël du 14, « marquer avant de couvrir ». Point B ci-dessous.
- **Corps du défenseur orienté, dos au but** : pas d'orientation dans le moteur.
- **Passes lobées et centres** : pas de point W.
- **213 tirs sur 310 sans coéquipier dans la surface** : défaut d'attaque, déjà traité par R179 et R189 (39 % des tirs au lot 13).
- **Part cadrée** : dispersion en jeu ouvert, sans source publiée (fiche 10).

## 10. Points sans source et questions pour la Recherche

- **L14-1** la défense connaît le point d'arrivée dès la frappe et sans délai. **L14-2** seuil de 24,5 m et « premier arrivé » près du but. **L14-3** pression en cosinus, nulle de côté et de dos. **L14-4** retour limité à sa moitié de terrain ; écart d'allure entre crans.

1. **Bloc d'un tir** : distance au tireur, jambe tendue ou glissade, moment du départ par rapport à la frappe, défenseur au sol ensuite.
2. **Défenseurs au moment du tir** : distance du plus proche, part des tirs avec 0, 1, 2 corps dans le triangle, part des tirs contrés sur un championnat (déjà cherchés le 13/12, non trouvés : ne relancer que sur une source nouvelle).
3. **Effet de la pression sur la précision d'un tir** selon la distance et le côté du défenseur (L14-3).
4. **Repli** : part des milieux et des attaquants qui reviennent, vitesse, à partir de quelle zone (L14-4).
5. **Sortie tardive près de la surface** : sort-on même sans pouvoir arriver avant le contrôle (L14-2) ?

## À VALIDER PAR RAPHAËL

A. **Près du but, quelqu'un sort toujours (R199)**, même s'il arrivera après le contrôle et même si c'est un central. *Proposition* : oui, c'est la suite de R160 ; *autre choix* : garder « personne ne sort s'il n'est pas à temps ».
B. **Si, une fois ce lot mesuré, le triangle reste souvent vide**, un marqueur pourra-t-il lâcher son attaquant pour se mettre entre le tireur et le but ? *Proposition* : ne rien changer maintenant et décider sur la mesure (b) ; ta règle « marquer avant de couvrir » reste en place. *Toujours ouverte : reprise au point A de la spec 16, qui améliore d'abord le placement sans y toucher.*
C. **Un défenseur dans le dos ne gêne plus du tout la visée (R200)**. La source dit « presque pas ». *Proposition* : zéro, faute de chiffre.
