# Lot 16 « défendre sa surface et le tir » : on contient au lieu de tacler, on se met sur la ligne de tir, le tir dévié repart (R212 à R217)

SOURCE : `memoire/seances/2026-12-23-diagnostic-lot-15/qualite-realisme.md` (causes 1, 2 et 4) ; `recherche/tactique/04-proteger-l-axe.md` (G1 à G4, G6), `05-jeu-de-tete-tacle-compensation.md` (T1, T2), `02` (D5, D8), `08-comportements-defense-attaque.md` (A8, A20), `09-principes-de-raphael-defense.md` (principe individuel 1), `12-tete-tir-de-premiere-gardien-coups-de-pied-arretes.md` (P1) ; `recherche/statistiques/05-table-de-reference-du-moteur.md` ; chapitre 7 du doc (« Duels et défense »). Code lu : `TaclerEtDribbler.cs`, `LeDefenseurDesigne.cs`, `ProtegerLAxe.cs`, `DefenseCollective.cs`, `SortirSurLePorteur.cs`, `Lot14.cs`, `ModeleDuTir.cs`, `TirEtGardien.cs`, `DuelsAuSol.cs`. Règles voisines : specs 01 (R52 à R57, R75 à R84, R97 à R102), 04 (R126, R127), 07 (R149 à R156), 08 (R160), 10 (R172), 11 (R182 à R184), 14 (R198, R199), 15 (R202, R203).

CE QUE LE JOUEUR CHERCHE À FAIRE : que ses défenseurs protègent leur but sans offrir de penalty, et qu'un tireur trouve un corps devant lui.

Écrit le 2026-12-23 par `design-tactique`. Spécification seulement : rien n'est codé ni mesuré. **Aucun chiffre n'est visé.** Les nombres des exemples et des scènes sont faits à la main ; le code fait foi au dernier chiffre.

## En bref, pour Raphaël

| Ce qu'on a vu | Règle | En une phrase |
|---|---|---|
| Le défenseur tacle dans sa surface comme au milieu du terrain | **R212** | Dans sa surface, il ne tacle que si laisser tirer est pire que risquer le penalty. |
| Il avance tout seul à distance de tacle et de dribble | **R213** | Dans et près de sa surface, il contient à 2 m, entre le porteur et le but. |
| Le marqueur reste à côté ou au-dessus de son homme | **R214** | Quand le ballon est près du but, il passe côté but, sur la ligne de tir de son homme. |
| Dès qu'un défenseur sort sur le receveur, son marqueur le lâche, trop tôt | **R215** | Il le garde jusqu'à ce que celui qui sort soit entre le receveur et le but. |
| Le défenseur en retard court vers le tireur et arrive après le tir | **R216** | En retard, il coupe vers la ligne de tir au lieu de courir au tireur. |
| Un tir contré s'arrête net et revient vers le tireur : jamais de corner | **R217** | Le tir dévié repart selon l'endroit du corps qu'il touche ; il peut finir en corner. |

Six interrupteurs éteints par défaut, une option `--avec-lot-16`, **une seule valeur nouvelle** (ce qu'un penalty coûte aux yeux du défenseur). Une question pour toi, en fin de document.

## 1. Diagnostic

Mesuré par la Qualité (6 matchs, sauf mention) : 24 fautes sur 119 dans la surface du fautif, dont 9 sur un dribble du porteur (R172) ; 14,1 % de fautes par duel dans la surface, 13,4 % de 16,5 à 35 m : le lieu ne change rien. 88 % des tirs sans défenseur dans le triangle (une graine). 57 tirs contrés, aucun derrière la ligne ; 0 sortie derrière la ligne après un défenseur, sur 145. Le lot 15 (10 matchs, `base`) compte 1,35 corner par équipe, dont 24 sur 27 après un arrêt repoussé.

Causes **lues dans le code** ; leur poids relatif n'est pas mesuré :

1. **Le test du tacle ne connaît pas la surface.** R80/R182 comparent une chance de gagner à un seuil. R184 supprime même le seuil pour « le dernier », y compris s'il est bien placé entre le porteur et le but (R212).
2. **R152 envoie le défenseur couvert à 1,5 m** (`tacle.distance`), donc sous les 2 m où le porteur peut le dribbler : tacles et fautes de dribble viennent de la même avancée (R213).
3. **Le marqueur membre de la ligne ne bouge qu'en largeur** (R149), et seulement des 65 % du chemin au cran 3 : il reste souvent plus haut que son homme, donc hors du triangle (R214).
4. **R198, 4 fait lâcher le receveur dès qu'un désigné sort**, alors que ce désigné est encore en moyenne à 4,1 m de sa place à l'arrivée du ballon (mesure du lot 14). En `differencie`, la part de tirs avec un corps dans le triangle a baissé de 55,5 à 47,9 % avec le lot 14 (R215).
5. **Le désigné en retard vise quand même le point à 2 m du receveur.** Il passe à côté de la ligne de tir au lieu de la couper (R216).
6. **R55 pose le ballon contré à l'arrêt, à 3 m vers le tireur** : une sortie derrière la ligne est presque impossible (R217).

**Ce qui n'est pas en cause** : le cercle de contre de 0,5 m. Quand un corps est dans le triangle, le lot 14 mesure 30,7 % de tirs contrés ; le réel donne 42 % « passage encombré » (A20, autre définition). On ne l'agrandit pas.

## 1 bis. Mesures du 24 décembre (outils de balayage ; candidate, 6 graines, par équipe et par match)

Reprise de cette spécification par le fil « fin du moteur » : R212 à R217 sont codées depuis le 24 décembre, chacune derrière un interrupteur éteint (`--lots r212-tacle-qui-vaut-le-penalty,…` ou `lot-16` ; plan `lot-16` de `./simu balayage`). Le test préparatoire `defenseur-prudent` (version minimale de R212) a été retiré ; sa mesure reste dans `qualite/balayage/2026-12-23/defenseur-prudent.csv`. Détails : `qualite/balayage/2026-12-23/carte-des-causes.md`.

- Fautes : 9,6, dont **3,2 dans une surface (33 %)** ; penaltys 3,0. Réel : 0,28 à 0,34 penalty par match, environ 1 à 1,5 % des fautes (`recherche/statistiques/05-reperes-fiche-d-arret.md`, `recherche/tactique/13-defenseur-dans-sa-surface.md`). Les fautes de dribble dans la surface ne font que 0,9 : **la cause principale est le tacle**, pas le dribble.
- La règle R181 (le suivant sort), retirée seule du candidat, fait passer les penaltys de 3,0 à 1,9 (R179 : 2,2 ; R184 : 2,5 ; R174 les réduit : 4,2 sans elle). Les défenseurs engagés plus tôt ou plus nombreux au contact causent les fautes en surface.
- **Défenseur prudent seul (version minimale de R212)** : penaltys 3,0 → 2,3, fautes en surface 3,2 → 2,7, mais tirs 32,2 → 35,6, cadrés 16,3 → 20,8 et **buts 9,2 → 16,9**. Sans tacle, le moteur n'a aucun autre moyen de défendre : c'est la preuve que **R212 ne doit pas être allumée sans R213 à R216** (contenir à 2 m, se placer sur la ligne de tir, couper vers la ligne de tir). À coder ensemble, et à mesurer ensemble puis règle par règle (plan `jeu-ouvert` donne le modèle : une configuration par règle retirée).
- Ce qu'on ne fait pas : corriger les buts. Un chiffre qui explose est un signal pour trouver un défaut, jamais une cible.

Sources nouvelles pour la section 2 : comportement du défenseur (retarder, rester debout, tacle en dernier recours) : `recherche/tactique/13-defenseur-dans-sa-surface.md` (manuel d'entraîneur, StatsBomb Owen 2015 : faute = 23,7 % de fautes + tacles tentés, le tacle glissé n'est rentable que sous 4,6 % de penalty ; fiabilité M, hypothèses de l'auteur). La question 2 de la section 10 (tacles dans la surface, penalty par tacle) reste **sans réponse chiffrée** dans les sources ouvertes lues.

## 2. Comportements réels reproduits

| N° | Comportement réel | Source, fiabilité | Règle |
|---|---|---|---|
| C1 | « Cadrer sans se jeter… retarder plutôt que tacler si le tacle n'est pas favorable. » | Fiche 09, principe individuel 1 (Raphaël) ; G2, D8 : **M** | R212, R213 |
| C2 | Attendre son moment (« bide your time »), sauf touche lourde. | T2 : **M** | R212, R213 |
| C3 | Le dernier défenseur « simply has to make a challenge ». | T1 : **M**, un seul cas | R212 |
| C4 | Une faute dans la surface coûte un penalty, marqué de 75 à 90 % ; xG historique environ 0,78. | P1 : **M à forte** | R212 |
| C5 | Rester entre l'attaquant et le but ; dans le dernier tiers, « marking, covering and defending the goal ». | G1, G4 : **M** | R213 à R216 |
| C6 | Un corps dans le triangle tireur–poteaux empêche le tir. | G2, G6 : **f**, déduction probable, non écrite comme règle | R214 à R216 |
| C7 | On ne laisse son homme que pour un danger plus grand. | D5 : **M** ; application au receveur : lecture de `design-tactique` | R215 |
| C8 | Dernier toucheur défenseur, ballon derrière la ligne : corner. | Lois du jeu (R203) | R217 |

**Contradiction tranchée** : T1 dit au dernier défenseur de s'engager, G2 lui dit de contenir. T1 parle d'un défenseur dont l'attaquant va marquer s'il ne fait rien ; G2 d'un défenseur bien placé. R212 distingue les deux par la chance de tir, sans rôle prédéfini.

## 3. Les règles

**Notations.** Repère de l'équipe E qui défend : (u ; v), u = distance à sa ligne de but, G = (0 ; 0), poteaux en v = ±3,66. **Surface** : u ≤ 16,5 et |v| ≤ 20,16, lignes comprises (le lieu du penalty de R202). D : le désigné. P : le porteur. W : le point d'arrivée d'une passe attendue, k_W ses pas restants (R198). **Triangle** d'un point X : `DansLeTriangleDuBut` (X et les deux poteaux, strictement dedans, centre du joueur).

### 3.1 Volet (a) : contenir dans sa surface

R212. **Dans sa surface, on ne tacle que si ça vaut le penalty.** Allumée, dans `TacleSelonR80`, **après** tous les tests actuels (R80, R182, R184), et si P est dans la surface de D : le geste n'est rendu que si **T < C**.

- C, ce que coûte de contenir : p(P), la chance de but d'un tir de P maintenant, sur la photo telle quelle.
- T, ce que coûte de tacler : **T = Pf × π + (1 − Pf) × (1 − Ps) × p₋(P)**.
  - Pf = borner(`faute.base` + `faute.part_dos` × [tacle de dos] ; `faute.min` ; `faute.max`) : la chance de faute de R82 à agressivité neutre, sans ρ (R183).
  - Ps : la chance de gagner le duel sur la situation, sans les attributs (`EstimationDuDuel.ChanceDeLaSituation`, R182).
  - p₋(P) : la même chance de tir, D retiré de la photo : battu, il est éliminé.
  - π = `penalty.valeur_crainte`, 0,78.
- p est la chance du modèle de tir (`DecisionDesJoueurs.ChanceDeTirLue`). Le calcul n'alimente ni les compteurs du porteur ni sa mémoire de visées.

1. R212 **retire** des tacles, elle n'en ajoute jamais : un tacle refusé par R80, R102 ou un délai reste refusé.
2. Égalité T = C : il contient.
3. Hors de la surface : rien ne change (une faute y coûte un coup franc).
4. L'agressivité (curseur et consigne) garde son effet par le seuil de R80 et la faute réelle de R82. Elle n'entre pas dans T : sinon un défenseur plus agressif, qui fait plus de fautes, taclerait moins.
5. Le duel prévu par le porteur (`LeDuelPrevu.cs`) appelle la même fonction : il s'attend donc à être contenu. Rien à recopier.
6. Calculée seulement quand un tacle allait être rendu : deux lectures du modèle de tir au plus par défenseur et par pas.
- **Sans source** : L16-1 (la forme de la balance, limitée au tir immédiat) ; L16-2 (le défenseur lit la vraie chance du modèle).
- Éteinte : R80, R102, R182, R184 telles quelles.

| Cas (à 50 partout ; p donnés à la main) | C | T | Décision |
|---|---|---|---|
| De face, entre P et le but : p 0,15 ; sans lui 0,30 ; Ps 0,65 | 0,15 | 0,078 + 0,9 × 0,35 × 0,30 = 0,17 | contient |
| De côté, hors du triangle : p 0,35 ; Ps 0,50 | 0,35 | 0,078 + 0,9 × 0,50 × 0,35 = 0,24 | tacle |
| De dos : p 0,35 ; Ps 0,35 | 0,35 | 0,195 + 0,75 × 0,65 × 0,35 = 0,37 | contient |
| De dos, P seul tout près du but : p 0,60 | 0,60 | 0,195 + 0,75 × 0,65 × 0,60 = 0,49 | tacle (dernier recours), si R80 ou R184 le permet |
| De côté, au bord de la surface : p 0,10 ; Ps 0,50 | 0,10 | 0,078 + 0,9 × 0,50 × 0,10 = 0,12 | contient |

R213. **Il contient.** Allumée (sans effet sans R152), dans `CibleDuPas`, ballon tenu : si P est dans la surface de D, **ou** si P + V_P × (`decision.periode` × 0,1 s) y est, alors `engage` est faux. D vise le point de R98 à `defense.distance_cadrage` (2,0 m), motif `cadrage`.
1. À 2,0 m, il n'est ni à portée de tacle (1,5 m) ni dribblable (borne de 2,0 m exclue). Si P vient sur lui, R212 juge le tacle.
2. « Près de sa surface » n'est donc pas une distance : c'est « le porteur y sera avant la prochaine décision » (0,5 s ; 2,5 m pour un porteur à 5 m/s).
3. Plus loin, R152 continue d'engager.
- **Sans source** : L16-3 (2,0 m et 0,5 s sont des valeurs du moteur, réemployées).
- Éteinte : R152.

### 3.2 Volet (b) : être sur la ligne de tir

R214. **Le marqueur se met côté but.** Allumée (exige R149), dans `PrendreLesMenaces`, une fois le preneur choisi. T = (U0 ; V0) sa place, M_X le point de marquage de X (à `marquage.distance`, 2 m, de D_X vers G : il est donc sur la ligne de tir de X) :
1. **kz′ = kz + h × (1 − kz)**, h étant l'entrée dans la zone de danger (R97 : 0 au bord, 1 après 3 m) ;
2. preneur hors de la ligne : cible T + kz′ × (M_X − T) ;
3. preneur membre de la ligne : v comme en 2, et **u aussi, mais seulement vers le bas** : u = U0 + h × (min(U0 ; u de M_X) − U0). Il ne monte jamais au-dessus de sa ligne ;
4. pour choisir le preneur, la durée de course d'un membre de la ligne se mesure jusqu'au point (u de 3 ; v de M_X) ;
5. le seul joueur déplacé est le preneur : R151 et R154 continuent de placer les autres membres sur la ligne de référence.
- La priorité « marquer avant de couvrir » est respectée : chacun garde son homme, mieux placé.
- **Prix à connaître** : un marqueur plus bas que sa ligne remet des attaquants en jeu. C'est aussi vrai dans le réel près du but ; compteur (e).
- **Sans source** : L16-4 (la montée progressive avec h).
- Éteinte : R149.

R215. **Le receveur garde son marqueur jusqu'à ce que celui qui sort soit entre lui et le but.** Allumée (exige R198), elle retouche R198, 4. Le receveur R d'une passe attendue n'est retiré des menaces que si un désigné sort sur lui **et** que ce désigné est dans le triangle de W sur la photo.
1. Sinon R reste une menace, lue **à W** : D_R = W, sans prolonger sa vitesse. Son rang dans la liste suit |WG|.
2. Le désigné n'est jamais son preneur (déjà vrai dans R149).
3. Relue à chaque pas. Seul le désigné libère le marqueur : si le marqueur se libérait par sa propre présence dans le triangle, il en sortirait puis y reviendrait sans cesse.
4. À la réception, R devient le porteur : il quitte les menaces, comme aujourd'hui.
5. S'applique aux preneurs de R149 (`DefenseCollective.cs`), pas à ceux de R101 (`ProtegerLAxe.cs`).
- **Sans source** : L16-5 (le moment exact du relais).
- Éteinte : R198, 4.

R216. **En retard, on coupe vers la ligne de tir.** Allumée (exige R199), pour le désigné pendant le vol d'une passe attendue, W près du but (u ≤ 24,5 m). Avec la mesure de R115 (`AccesAuPointDeCadrage`) :
1. il peut être à K\* (2 m de W) en k_W + `controle.delai` pas au plus : rien ne change ;
2. sinon il vise Q(s), le point du segment W–G à s mètres de W. s va de 2,0 m à (2,0 + |WG|)/2 (la borne de R101) par pas de 0,5 m, borne ajoutée. Il prend le **plus petit s** atteint dans ce délai ;
3. aucun n'est atteint : celui du plus petit temps ; à égalité, le plus petit s ;
4. refait à chaque pas ; motif `ligne_de_tir`, allure 1. À la réception, R98 et R213 le ramènent vers 2 m ;
5. une seule fonction pour la cible posée et pour les prévisions (`CibleDuPas`). Le choix **du** désigné (R199) ne change pas.
- **Limite** : être dans le triangle n'est pas bloquer. Pour W à 16 m, un corps de 0,5 m placé à 6 m du tireur couvre ± 4,8° sur les ± 12,9° du but ; à 2 m, ± 14,5°.
- Le pas de 0,5 m est une précision de calcul, pas un réglage.
- **Sans source** : L16-6 (couper plutôt que courir au tireur ; déduit de G1 et G2).
- Éteinte : K\*.

### 3.3 Le tir dévié

R217. **Le tir dévié garde sa vitesse** (`tech-moteur-physique`, dans `Contrer`). Qui contre et quand ne changent pas (R55). Allumée, le ballon n'est plus posé à l'arrêt :
1. I : point d'entrée de la trajectoire dans le cercle du contreur (`tir.rayon_contre`). **n** : du centre du contreur vers I. **V** : vitesse horizontale du ballon à cet instant. Vn = (V·n) n ; Vt = V − Vn ;
2. nouvelle vitesse : **V′ = −`ballon.rebond` × Vn + `ballon.conservation_rebond` × Vt** (0,5 et 0,6 : les parts du rebond au sol) ;
3. frappe partie de l'intérieur du cercle : I est le point de départ ; si V·n ≥ 0 (le ballon s'éloigne déjà), V′ = 0,6 × V ; si I est au centre, n = −V/|V| ;
4. le ballon est libre, en I, à sa hauteur, vitesse verticale nulle, `Retombees` à 0 ; il se déplace dès le pas suivant (R12) ;
5. dernier toucheur : le contreur. Donc derrière la ligne : **corner** (R203) ; en touche : R63. Le contreur ne peut pas le contrôler pendant `controle.delai_passeur` (déjà vrai) ; tous les autres, gardien compris, le jouent comme un ballon libre ;
6. il entre dans le but : but (R64). Compteur (g) ;
7. la ligne `tir`, issue `contre`, ne change pas. **Aucun tirage** : celui de l'éventail (R55) disparaît ;
8. le porteur continue d'estimer qu'un tir contré ne marque pas (R133).
- `tir.rebond_contre` et `tir.eventail_contre` ne servent plus que règle éteinte.
- **Sans source** : L16-7 (un corps rend-il le ballon comme le sol ?). Les parts sont réemployées, pas mesurées.
- Éteinte : R55.

| Décalage du corps, en part du rayon (b) | Le ballon | Vitesse, tir à 23 m/s |
|---|---|---|
| 0 (plein corps) | revient vers le tireur | 11,5 m/s |
| 0,7 | part presque de côté (86°) | 12,7 m/s |
| 0,9 | continue vers la ligne, dévié de 48° | 13,4 m/s |
| 0,97 | continue, dévié de 26° | 13,7 m/s |
| 1 (effleuré) | continue tout droit, ralenti | 13,8 m/s |

Le ballon avance encore vers la ligne si b > 0,674.

### 3.4 Ordre, hasard, symétrie

**Limite acceptée** : la défense que le porteur projette avant de passer (R156, `DefenseProjeteeDe`) a son propre calcul. Elle envoie le presseur vers K et ne déplace pas les marqueurs. Elle ne prévoit donc ni R214, ni R215, ni R216 : le passeur sous-estime un peu la défense, dans les deux camps. On ne la touche pas dans ce lot.

Ordre du pas : ballon lu (R198), désignation (R199), preneurs (R215 puis R214), couvreur, fermeurs, R154, allures, désigné (R212 pour le geste, R213 ou R216 pour la cible) ; à la frappe : R55 puis R217. **Mémoire** : aucune. **Hasard** : aucun tirage ajouté. Un tacle retiré par R212 retire ses tirages ; R217 retire celui de l'éventail. **Miroir** : tout est écrit dans le repère de l'équipe qui défend. **Aucun « plus proche » désigné d'avance** : désigné et preneur restent choisis par la durée de course.

## 4. Données

| Nom | Type, bornes | Départ | Source | Montré au joueur |
|---|---|---|---|---|
| `penalty.valeur_crainte` | nombre, 0 à 1 | 0,78 | P1 (xG historique d'un penalty) | caché |

C'est ce que le défenseur **craint**, pas ce que le moteur marque sur penalty (54,2 % au lot 15). On ne l'aligne pas sur le moteur. Réemployées sans changement : `tacle.distance`, `defense.distance_cadrage`, `decision.periode`, `marquage.distance`, `controle.delai`, `ballon.rebond`, `ballon.conservation_rebond`, `faute.*`. Aucun attribut ni réglage tactique nouveau.

| Règle | Propriété | Clé `regles_allumees` | Exige (sinon sans effet) | Agent |
|---|---|---|---|---|
| R212 | `AvecTacleQuiVautLePenalty` | `tacle_qui_vaut_le_penalty` | R202, R133 | `tech-moteur-ia` |
| R213 | `AvecContenirDansSaSurface` | `contenir_dans_sa_surface` | R152 | `tech-moteur-ia` |
| R214 | `AvecMarqueurCoteBut` | `marqueur_cote_but` | R149 | `tech-moteur-ia` |
| R215 | `AvecReceveurGarde` | `receveur_garde` | R198, R149 | `tech-moteur-ia` |
| R216 | `AvecCoupeVersLaLigneDeTir` | `coupe_vers_la_ligne_de_tir` | R199 | `tech-moteur-ia` |
| R217 | `AvecTirDevie` | `tir_devie` | R55 | `tech-moteur-physique` |

Un record `InterrupteursDuLot16`, sur le modèle de `InterrupteursDuLot15`.

**Option** `--avec-lot-16` : les six. Refusée sans les treize options `--avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic --avec-valeur-de-la-possession --avec-contacts-et-duels --avec-jeu-ouvert --avec-lot-12 --avec-lot-13 --avec-lot-14 --avec-lot-14b --avec-lot-15`, avec la commande entière dans le message. `match`, `rejouer` et `lot --differencie` l'acceptent ; un test le vérifie. Le programme `mesure_valeur_de_la_possession` accepte `+212` … `-217` et `l16`.

## 5. Compteurs et auto-évaluation

Hors journal, bloc « Lot 16 (R212 à R217) ». **\*** : compté aussi lot éteint.
- (a)\* dans la surface, de 16,5 à 35 m, plus loin : duels par type (tacle, dribble seul), fautes par type, fautes par duel ; penaltys ;
- (b) R212 : tacles jugés, retirés, gardés ; par angle (face, côté, dos) ; moyennes de C et de T ;
- (c) R213 : pas où elle a remplacé un engagement ;
- (d)\* au pas de chaque frappe, par bande (0-6, 6-12, 12-18, 18-25, 25 m et plus) : tirs avec 0, 1, 2 corps ou plus dans le triangle ; pour chacun tirs, contrés, buts ; rôle de ces corps (désigné, preneur, couvreur, fermeur, aucun) ;
- (e) R214 : preneurs plus bas que leur ligne ; attaquants qu'ils remettent en jeu ;
- (f) R215 : pas où le receveur est resté gardé ; R216 : coupes, s choisi, corps dans le triangle de W à l'arrivée\* ;
- (g)\* tirs contrés, suite : corner, touche, repris par l'attaque, par la défense, par le gardien, but ; sorties derrière la ligne par dernier toucheur.

**Contrôle du comportement, par oui ou non** (c'est lui qui dit si le lot fait ce qu'il annonce) : tacle-t-on moins souvent, par porteur approché, dans la surface qu'en dehors ? les tacles restants sont-ils ceux où C est haut ? y a-t-il plus souvent un corps dans le triangle, sur `base` **et** sur `differencie` ? des tirs contrés finissent-ils derrière la ligne ?

**Contre la table 05** : lire, écrire à côté du réel, **ne rien régler** : tirs (L1), cadrés (L2), buts (L3, L4), tacles (L19), fautes (L20), cartons (L21), corners (L24), tirs sous pression (L27), distance des tirs (L28). Sans repère : tirs contrés (L32), penaltys (aucune ligne). Un écart sert à chercher un défaut, jamais à changer 0,78 ou une part de rebond.

**À annoncer avant de coder** (effets attendus, à vérifier, aucun n'est un critère) :
- moins de tacles dans la surface, donc le porteur y garde plus souvent le ballon : tirs et buts peuvent monter ;
- le total des fautes peut baisser, alors qu'il est déjà bas (10,05 par équipe, réel 10,7 à 13) ;
- R212 s'appuie sur les chances de tir du moteur, encore trop hautes (38 % de buts par tir dans la surface) : C est trop grand, il taclera donc plus que ne le ferait un vrai défenseur ;
- les fautes de dribble (9 sur 24) ne baissent que par R213 : R172 n'est pas touchée ;
- le hors-jeu peut baisser (R214) ; des buts déviés apparaissent (R217) ;
- les corners resteront sans doute rares : dégagements et centres déviés sont hors du lot.

## 6. Validation : situations S163 à S169

Tous les joueurs à 50, consignes au cran 3, sauf mention. Chaque scène a sa variante `sans-regle`. **Si une scène ne montre pas ce qu'elle annonce, on change ses positions, jamais le constat ni une valeur.**

| Scène | Mise en place, repère (u ; v) | On doit voir | Sans la règle |
|---|---|---|---|
| **S163** R212 | P (12 ; 0) tient le ballon. (a) D (10,6 ; 0), un couvreur derrière. (b) D (12 ; 1,4), hors du triangle. (c) mêmes places que (a), 10 m plus loin du but. (d) (a), agressivité au cran 5 | Décision = signe de T − C, recalculé par le test. (a) et (d) : pas de tacle ; (b) : tacle ; (c) : comme sans la règle | (a) et (d) : tacle |
| **S164** R213, **l'autre bouge** | P (22 ; 6) conduit à 5 m/s vers le but, D (17 ; 4) couvert | D engage tant que P n'est pas à 0,5 s de la surface, puis recule en restant à 2 m ; aucun DRIBBLER possible tant qu'il est à 2 m | D vient à 1,5 m |
| **S165** R214, **l'autre bouge** | Ballon tenu à (18 ; −6). X part de (15 ; 6) à 5 m/s vers la ligne de but. Marqueur membre de la ligne, place (14 ; 3) | Sa cible passe côté but : pour D_X = (11 ; 6), M_X = (9,24 ; 5,04) ; il entre dans le triangle de X. La cible des autres membres est la même qu'avec `sans-regle` | Cible (14 ; 4,33) : plus haut que X |
| **S166** R215 | Passe attendue en W (12 ; 5), désigné à 6 m de W, marqueur près de (10 ; 4). (b) le désigné est déjà dans le triangle de W, en (9 ; 3,75) | (a) le marqueur garde R, cible M_W = (10,15 ; 4,23) ; (b) il est libéré | (a) il est libéré aussi |
| **S167** R216, **l'autre bouge** | Passe vers R qui court ; W (16 ; 0), arrivée dans 1,1 s ; désigné (9 ; 3) à l'arrêt | K\* est à 5,8 m : trop loin en 1,3 s. Il coupe vers Q, s = 5,5 m, soit (10,5 ; 0), et il est dans le triangle à la réception | Il court vers (14 ; 0), encore en chemin |
| **S168** R217 | Tir imposé à ras de terre depuis (16 ; 0) vers (0 ; 0), 23 m/s ; contreur en u = 14, décalé de 0 / 0,45 / 0,5 m | 0 : le ballon revient ; 0,45 : il sort derrière la ligne, à environ 16 m du centre du but, **corner** ; 0,5 : il continue droit, ralenti, le gardien le joue | Ballon à l'arrêt, à 3 m, côté tireur |
| **S169** | Scènes d'avant rejouées, lot allumé : S17, S31 à S34, S50, S95 à S102, S126 à S129, S147 à S151, S153 à S161 | Chaque constat tient, ou l'écart est expliqué par une règle du lot et écrit dans le rapport | — |

Le calcul de S167 emploie le départ arrêté sans freinage ; la mesure du moteur peut donner un s un peu plus grand.

**Tests de sens** :
1. lot éteint : empreintes d'avant au bit près. Sans option : graine 42 `6adb.4c65.52ef`, 18 `6902.564c.223a` ; options jusqu'au lot 15 : 42 `a181.2c32.b704`, 18 `a657.857a.cf13` ;
2. chaque interrupteur seul change quelque chose dans sa scène, et rien si la règle qu'il exige est éteinte ;
3. R212 : sur une même photo, l'ensemble des tacles allumé est inclus dans l'ensemble éteint ; hors de la surface il est identique ; un cran d'agressivité de plus ne retire jamais un tacle ; π plus grand n'en ajoute jamais ;
4. R214 : la cible d'un membre de la ligne n'est jamais plus haute que sa place ; h = 0 : R149 au bit près ;
5. R216 : à temps pour K\*, cible identique ; Q toujours sur le segment W–G ;
6. R217 : |V′| ≤ 0,6 × |V| ; b et −b donnent deux trajets miroirs ; aucun tirage ;
7. équipes échangées et terrain retourné : mêmes décisions ; même graine : même match.

## 7. Ordre de travail et critères de fin

1. Compteurs \* d'abord, lot éteint : l'état de départ sur `base` et `differencie`, graines 3 à 12.
2. R217 seule (`tech-moteur-physique`), S168.
3. R212 et R213, S163 et S164.
4. R214, R215, R216, S165 à S167.
5. Tout allumé : S169, puis `+212` à `+217` une par une, puis `l16`, mêmes graines.

**Fini quand** : S163 à S169 passent ; les tests de sens passent ; l'option est refusée et acceptée comme en section 4 ; la section 5 est remplie avec ses oui et ses non, même mauvais ; aucune valeur n'a été changée pour rapprocher un chiffre. Une réponse « non » se rapporte avec sa cause lue dans les compteurs ; elle ne se corrige pas dans ce lot.

**Pour Raphaël** : regarder S163 (a) et (b) à la suite. Le même défenseur contient quand il est devant l'attaquant, et tacle quand il est à côté de lui et que le but est ouvert. Puis S168 : le même tir, trois décalages du corps, trois suites.

## 8. Ce que le joueur voit, clubs adverses, exemples, cas limites

**Ce que le joueur voit** : dans les moments joués, le défenseur recule face au porteur, le marqueur passe côté but, le ballon dévié sort en corner. Dans le journal : moins de penaltys pour un tacle inutile, des corners après un tir contré. Jamais C, T ni une chance de but.

**Clubs adverses** : les mêmes règles, aux mêmes conditions, dans les deux sens. Aucun défenseur ne connaît une donnée cachée de l'attaquant : Ps ignore les attributs. La chance de tir lue par R212 est la vraie, pour les deux camps (L16-2).

**Exemples chiffrés**
1. *Courant.* Le n° 10 entre dans la surface, le défenseur est à 1,4 m devant lui. Contenir coûte 0,15, tacler 0,17 : il contient. L'attaquant tire, le corps à moins de 2 m peut contrer.
2. *Limite.* L'attaquant est seul à 6 m, le défenseur revient dans son dos. Contenir coûte 0,60, tacler 0,49 : il tacle, avec une chance sur quatre de donner un penalty.
3. *Le joueur se trompe.* Il monte l'agressivité au cran 5 pour « gagner les duels ». Dans sa surface, R212 retient encore les mauvais tacles. Mais chaque tacle gardé fait plus souvent faute (0,18 de face au lieu de 0,10, R82) : il concède plus de penaltys par tacle, sans qu'aucun message ne le lui dise.

**Cas limites**
1. P sur la ligne de la surface : dedans (comme R202). D dehors, P dedans : R212 joue, la faute est jugée au lieu du porteur.
2. Pas de gardien dans la cage : p monte, C aussi : il tacle plus volontiers.
3. Un second défenseur taclerait aussi : impossible, seul le désigné tacle.
4. X à moins de 2 m de G : M_X = G ; le membre de la ligne descend jusqu'au but. Voulu.
5. Passe déviée ou contrôlée ailleurs : plus de passe attendue, R215 et R216 s'arrêtent au pas suivant.
6. Passe lobée ou centre : pas de W, R215 et R216 ne jouent pas.
7. Tir contré pile sur la ligne de but : le ballon est posé en I, dans le terrain ; il sort au pas suivant.
8. Tir de penalty, coup franc, tête : R217 joue dès que R55 déclare un contre.
9. Deux corps sur la trajectoire : R55 garde le premier. Le ballon dévié est ensuite libre : il n'est plus « contré », il peut être contrôlé.

## 9. Hors périmètre

- **Dégagements et centres déviés vers le corner** (R53) : destination sans source (question 4). Sans doute la plus grande part des corners manquants.
- **Tacle qui sort le ballon** en touche ou en corner : R84 ne connaît que gagné, éliminé, faute.
- **Chance de faute propre au dribble** (R172) : une source d'abord (question 2).
- **Défenseur qui se jette** devant la frappe : pas d'armé de frappe dans le moteur.
- Orientation du corps ; prudence du joueur averti ; coup franc direct dangereux au bord de la surface.
- Part des tirs prise par les n° 10 et 11, tirs trop nombreux, tir au premier choix : causes 3 et 5 du diagnostic, autre lot.
- Penalty marqué à 54,2 % : `tech-moteur-physique`.

## 10. Points sans source et questions pour la Recherche

| N° | Point sans source |
|---|---|
| L16-1 | La balance du tacle ne compte que le tir immédiat : ni passe, ni dribble, ni ballon regagné |
| L16-2 | Le défenseur estime sans erreur la chance de but |
| L16-3 | Contenir à 2,0 m ; commencer 0,5 s avant la surface |
| L16-4 | Le marqueur passe côté but progressivement avec l'entrée dans la zone |
| L16-5 | Le moment où le marqueur passe le receveur à celui qui sort |
| L16-6 | En retard, couper vers la ligne de tir plutôt que courir au tireur |
| L16-7 | Le rebond du ballon sur un corps (0,5 et 0,6 viennent du sol) |

Questions, par ordre d'utilité :
1. **Tir contré** : direction et vitesse après le contact ; part qui finit en corner, en touche, chez l'attaque, dans le but ? (L16-7)
2. **Tacles dans la surface** : combien par match, fautes par tacle et par dribble subi, dans la surface et dehors ? Penaltys par match, et leur origine ? (R212 ; la table 05 n'a aucune ligne)
3. **Contenir** : à quelle distance se tient un défenseur face au porteur, dans et hors de sa surface ? (L16-3)
4. **Corners** : de quoi viennent-ils (tir contré, arrêt, centre dévié, dégagement, tacle) ? Où vont les dégagements ?
5. **Défenseur en retard** : que lui apprend-on, fermer l'angle ou aller au tireur ? Quand un marqueur passe-t-il son homme ? (L16-5, L16-6)
6. **Corps sur la ligne de tir** : quelle part des tirs a un défenseur dans le triangle ? À relancer seulement si une source nouvelle apparaît.

StatsBomb Open Data reste exclu (licence).

## À VALIDER PAR RAPHAËL

**A. Un défenseur peut-il lâcher son homme pour se mettre devant un tireur que personne ne gêne ?** (la question B du lot 14, toujours ouverte). Tu as décidé « marquer avant de couvrir » : quand tous les défenseurs ont un homme, personne ne reste pour la ligne de tir.
- **Option proposée** : non pour l'instant. R214 à R216 améliorent le placement **sans** toucher à ta décision. On mesure ; si le triangle reste le plus souvent vide faute de joueur libre, je te repose la question avec le chiffre.
- Autre option : oui, le marqueur de l'attaquant le moins dangereux se met devant le tireur. Le prix : une passe à cet attaquant le trouve seul. Ce serait une règle de plus, à écrire.
