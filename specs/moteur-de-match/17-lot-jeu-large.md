# Lot 17 « jeu large » : une passe vers l'aile vaut aussi l'espace qu'elle rouvre dans l'axe (R218)

SOURCE : `qualite/balayage/2026-12-23/carte-des-causes.md` (« Progression vers les côtés », « Pourquoi le ballon ne va pas aux joueurs larges ») ; `recherche/statistiques/06-jeu-par-les-cotes.md`, `07-touches-des-joueurs-larges.md` ; `recherche/tactique/02-comportements-defensifs.md` (D1, D5), `04-proteger-l-axe.md` (principe 5, G1, G5), `08-comportements-defense-attaque.md` (sujets 2, 5, 6, 7 ; A2, A10, A11, A15, A20), `09-principes-de-raphael-defense.md` (collectifs 1 et 2) ; chapitre 6 du doc (« Progression », cinq couloirs). Code lu : `ValeurDuJeu.cs`, et en partie `LePorteurDecide.cs`, `ValeurDeLaPossession.cs`, `Interrupteurs.cs`, `MoteurAgents.cs`. Règles voisines : R21, R25 (spec 01), R35, R37, R38 (spec 01), R140 à R148 (spec 06), R150 (spec 07), R164 (spec 09), R174, R175, R177 (spec 11).

CE QUE LE JOUEUR CHERCHE À FAIRE : face à une équipe regroupée dans l'axe, faire passer le ballon par les côtés pour l'obliger à s'étirer, puis profiter de la place libérée.

Écrit le 2026-12-24 par `design-tactique`. Spécification seulement : rien n'est codé ni mesuré. **Aucun chiffre n'est visé** : un chiffre du moteur est un signal, jamais une cible. Les nombres des exemples sont calculés à la main ; le code fait foi au dernier chiffre.

## En bref, pour Raphaël

| Ce qu'on a vu | Règle | En une phrase |
|---|---|---|
| Les joueurs larges sont bien placés, mais le porteur ne leur donne presque jamais le ballon | **R218** | Une passe vers un joueur large et libre vaut un peu plus quand la défense est resserrée dans l'axe, parce qu'elle l'oblige à se déplacer. |

Un interrupteur, éteint par défaut ; une option `--avec-lot-17` ; **une seule valeur nouvelle**. Une question pour toi, en fin de document.

**À savoir avant de commencer** : le calcul à la main dit que cette règle comble moins de la moitié de l'écart habituel. Elle fera choisir l'aile dans les cas les plus nets, sans doute pas partout. Si c'est insuffisant, on cherchera l'autre cause (section 1) ; on ne gonflera pas la valeur.

## 1. Diagnostic

Mesuré par la Qualité (graine 1, candidate, **un seul match**, joueurs larges = n° 2, 5, 6, 9) :

- placés de 15 à 27 m de l'axe : le placement n'est pas en cause ;
- offerts dans 4 415 décisions sur 4 422, réussite médiane 0,74 : la vision et la passe non plus ;
- choisis 18 fois (0,4 %), avec un écart médian de 0,0127 contre la meilleure option ;
- passe large : 22 à 27 m, p de 0,66 à 0,69, contre 8 m et 0,75 ; valeur du lieu q de 0,017 à 0,024, voisine.

Sur 6 graines : 26 % des passes arrivent aux ailes, 16 % dans les tiers d'extrémité.

**Lecture, qui corrige la première impression.**

1. **0,0127 n'est pas un petit écart.** L'échelle est la probabilité de but, dont la carte de fond ne dépasse pas 0,0625 (`menace.max`). L'écart vaut plus de la moitié de la valeur entière d'un lieu large (0,017 à 0,024).
2. **La longueur de la passe n'en explique qu'une petite part.** Passer p de 0,675 à 0,75 rapporte environ 0,075 × (0,0205 + 0,0116) = 0,0024, soit un cinquième de l'écart (0,0116 : la perte à 66 m de notre but, carte de fond seule).
3. **Le reste vient de ce que vaut l'option gagnante**, que la carte des causes ne détaille pas : laquelle gagne, et par quelle composante (`tir`, `course`, `course_aile`, `fond`, `suite`) ? C'est la première mesure à faire (section 7, étape 1).

**Ce qui manque dans le code** :

- la carte de fond (R140) ne connaît que la distance au but ; R175 y ajoute l'espace devant le receveur ;
- la suite (R164) compte déjà la passe suivante, mais sur une défense **presque figée** : la projection Π ne déplace que le presseur, le couvreur, la ligne qui recule et le gardien. Le bloc n'y coulisse pas ;
- or, dans le match, le bloc coulisse : la place de chaque défenseur suit la largeur du ballon (R21), et R150 la fait suivre où va le ballon. **Le porteur ignore donc un effet que le moteur exécute.** C'est ce que R218 lui fait voir.

## 2. Comportements réels reproduits

Fiabilité : **F** forte, **M** moyenne, **f** faible.

| N° | Comportement réel | Source, fiabilité | Place dans R218 |
|---|---|---|---|
| C1 | On joue large pour attirer des défenseurs puis trouver l'espace libéré, ou pour créer une supériorité sur un côté. | Fiche 07, fait 8 (FA, Euro 2020) : **M** pour le principe, aucune fréquence | La règle entière (supériorité : hors périmètre) |
| C2 | Les ailiers larges étirent le terrain ; face à un bloc qui ferme l'axe, l'espace est sur les côtés. | Fiche 08, sujet 7 (A11, A15) : **F** | O et M |
| C3 | Le bloc se décale vers le ballon d'un seul tenant ; le côté opposé se resserre. | Fiche 04, principe 5 (G1, G5) ; fiche 02 (D1, D5) ; fiche 09, collectif 2 : **bonne pour le sens, aucune mesure de l'ampleur** | M |
| C4 | La défense accepte de laisser libres les zones près des touches : l'axe d'abord. | Fiche 08, sujet 2 (A2) : **F** pour le sens | Être large et libre ne suffit pas : c'est l'axe rouvert qui vaut |
| C5 | On surcharge un côté, puis on renverse vers l'ailier resté large. | Fiche 08, sujet 5 (A10) : **M** | Condition « changer de tiers » |
| C6 | Un tir sans pression marque plus (15 %) qu'un tir sous forte pression (8 %). | Fiche 08, sujet 6 (A20 : 8 909 tirs, une saison) : **F** pour ce championnat | La valeur de départ de κ |

**Repères de contrôle, jamais des cibles.** Un ailier fait environ 70 % des passes d'un milieu axial (fiche 07, fait 5 : Super League chinoise 2018, passes **émises**, à recontrôler). Les chances en jeu ouvert se répartissent à peu près en tiers (fiche 06, fait 1). Aucune source lue ne donne la part des passes **dirigées** vers un joueur large.

## 3. La règle

**Notations.** Repère de l'équipe du porteur : (u ; v), u vers le but adverse, v = 0 dans l'axe, but adverse en (105 ; 0) ; ℓ = 68 m, la largeur. **Tiers** : axial si |v| ≤ ℓ/6 (11,33 m), sinon latéral, gauche ou droit : la définition de l'outil de balayage. P0 = (u0 ; v0) : le porteur. J : le receveur. L = (lu ; lv) : le lieu où la passe est jouée (R141 : la rencontre W au sol ; le point visé D pour une lobée). C = (lu ; 0) : le point de l'axe à la même hauteur. B : la carte de fond (R140).

R218. **La passe qui étire.** Allumée (exige R140 et R141), pour une passe au sol ou lobée du porteur vers un partenaire de champ J : si L est dans un tiers latéral et si P0 n'est pas dans **ce même** tiers, la valeur du lieu V (Q de R141, ou V_n de R164) devient **V + E** dans la note :

**note = p × (V + E) − w × (1 − p) × Qadv**, avec **E = κ × O × M × r × B(C)**.

- **κ** = `etirement.part`, 0,47 : la part de la valeur de l'axe qu'un étirement complet rend. Seule valeur nouvelle.
- **O**, le receveur est-il libre ? O = 1 − π(L), π étant la pression de R35 lue en L sur la photo : somme, sur les adversaires de champ, de (1 − distance / `pression.rayon`) quand elle est positive, plafonnée à 1. Plus proche défenseur à 4 m ou plus : O = 1 ; seul et à 2 m : 0,5.
- **M**, la défense est-elle resserrée ? Parmi les adversaires de champ côté but (u ≥ lu), la part de ceux du tiers axial. Ce sont eux que le ballon sur l'aile oblige à se déplacer. Aucun adversaire côté but : M = 0.
- **r**, le ballon peut-il revenir dans l'axe ? r = bornerP(`passe.reussite_base` − `passe.perte_par_metre` × |lv|) : la réussite de base d'une passe de L à C (R37), sans pression ni fermeture.
- **B(C)** : ce que vaut l'axe à cette hauteur.

1. **Unité** : B(C) est une probabilité de but, les quatre autres facteurs vont de 0 à 1. E ne dépasse donc jamais κ × `menace.max` = 0,029.
2. E ≥ 0 : la règle n'abaisse aucune note et n'ajoute aucune option.
3. Tout se lit sur la photo du pas. Pas sur Π : le presseur imaginé y est déjà arrivé à 2 m, alors que c'est justement sa sortie qui étire le bloc.
4. **Une seule fois par décision** : E s'ajoute à la première passe seulement, jamais dans les passes de suite de R164 (`NoteDUneSuite`). Ni la mémoire des valeurs ni les réductions exactes de R164 ne changent.
5. R144 (attendre le démarquage) note les mêmes passes avec la même fonction : E y entre aussi, lu sur la photo avancée. Attendre et passer restent comparés sur la même base.
6. R104 (le défenseur anticipe) lit les notes du porteur : il s'attend donc aussi à la passe large. Voulu : la défense n'est pas prise en défaut par une valeur qu'elle ignore.
7. Conduites, dribble, centre, tir, dégagement : rien ne change. La relance du gardien et les remises jouées par une passe suivent la règle, comme toute passe.
8. **Le porteur ne lit que des positions visibles.** Il ne lit pas la tactique adverse, qui dirait de combien le bloc coulissera : c'est caché. M en est l'estimation.
- **Pourquoi ce n'est pas compté deux fois avec R164** : la suite compte ce que vaut la passe suivante contre les défenseurs là où ils sont ; E, ce que leur départ ajoute. Un recouvrement reste possible (L17-5).
- **Où coder** : une fonction `ValeurDeLEtirement`, appelée par `NoteEnButDeLaPasseAuSol` et `NoteEnButDeLaPasseLobee` (`ValeurDuJeu.cs`), qui ajoutent p × E. Les notes du porteur gardent E à part (`ValeurNotee`, champ `Etirement`), sans toucher Q ni la composante.
- **Sans source** : L17-1 à L17-6.
- Éteinte : la note de R140, au bit près.

| Cas (porteur en (60 ; 3), J en (66 ; 22), B(C) = 0,0264, r = 0,818) | O | M | E | p × E, p = 0,74 |
|---|---|---|---|---|
| J libre, 6 défenseurs sur 8 dans l'axe | 1 | 0,75 | 0,0076 | 0,0056 |
| J libre, 2 sur 8 dans l'axe : bloc déjà étiré | 1 | 0,25 | 0,0025 | 0,0019 |
| Un défenseur à 1 m de J, 6 sur 8 dans l'axe | 0,25 | 0,75 | 0,0019 | 0,0014 |
| Porteur déjà à droite, en (60 ; 15) | – | – | 0 | 0 |

Le premier cas est favorable, et il rapporte 0,0056 pour un écart médian de 0,0127.

**Hasard** : aucun tirage ajouté ni retiré ; le choix peut changer, donc la suite du match aussi. **Mémoire** : aucune. **Miroir** : v et −v donnent la même valeur. **Coût** : une lecture des adversaires par passe évaluée, aucune projection.

## 4. Données

| Nom | Type, bornes | Départ | Source | Montré au joueur |
|---|---|---|---|---|
| `etirement.part` | nombre, 0 à 1 | 0,47 | 1 − 8/15 : la part de réussite qu'un tir perd sous forte pression (A20). Transposée du tir à l'espace : **sans source** (L17-1) | caché |

Réemployées sans changement : `pression.rayon` (4 m), `passe.reussite_base` (0,95), `passe.perte_par_metre` (0,006), `menace.max`, `valeur.plancher`, `valeur.portee`. Le tiers vient de la largeur du terrain. Aucun attribut ni réglage tactique nouveau.

| Règle | Propriété | Clé `regles_allumees` | Exige (sinon sans effet) | Agent |
|---|---|---|---|---|
| R218 | `AvecPasseQuiEtire` | `jeu_large` | R140, R141 | `tech-moteur-ia` |

Un record `InterrupteursDuLot17(bool JeuLarge = false)`, sur le modèle de `InterrupteursDuLot16`. **Option** `--avec-lot-17`, avec les mêmes options exigées que `--avec-lot-16` ; **le lot 16 n'est pas exigé**. Balayage : `r218-jeu-large`, dans `LotsAjoutes`. `specs/modele-de-donnees.md` (section 12) reçoit le champ `Etirement` au moment du code.

## 5. Compteurs et mesures avant/après

Hors journal, bloc « Lot 17 (R218) ». **\*** : compté aussi lot éteint. « Joueur large » : receveur dont L est dans un tiers latéral.

- (a)\* passes vers un joueur large : offertes, choisies, réussies ; par tiers du porteur ; au sol, lobées ;
- (b)\* quand un joueur large est offert et refusé : l'option gagnante, **sa composante**, l'écart de note ;
- (c) E : nombre de passes où E > 0 ; moyennes de O, M, r, E ; choix que R218 a changés (la meilleure note sans E était une autre option) ;
- (d)\* **l'étirement a-t-il lieu ?** Après une passe reçue par un joueur large : M à la frappe, puis 1, 2 et 3 s plus tard ; et la passe suivante revient-elle dans le tiers axial ?
- (e)\* décisions par joueur, larges et axiaux ; entrées dans le dernier tiers par tiers de largeur.

**Mesures avant/après**, candidate puis candidate + R218, mêmes graines, 20 au moins (6 graines ne tranchent pas) :

| Mesure | Avant, déjà connu (par équipe et par match) | Après |
|---|---|---|
| Passes vers les joueurs larges | 18 choisies sur 4 415 offres (graine 1, les deux équipes) | à mesurer |
| Passes arrivant aux ailes ; dans les tiers d'extrémité | 26 % ; 16 % (6 graines) | à mesurer |
| Centres ; décisions offrant un centre | 1,4 ; 19 dans le match (graine 1) | à mesurer |
| Corners | 1,1 (10 graines) | à mesurer |
| Tirs ; cadrés | 33,0 ; 17,2 (10 graines) | à mesurer |
| Buts | 9,4 (10 graines) | à mesurer |
| Penaltys ; fautes | 3,0 ; 10,2 (10 graines) | à mesurer |
| Passes ; pertes sur passe large | 427 (10 graines) ; inconnu | à mesurer |

L'état « avant » est à refaire sur les mêmes 20 graines.

**Contrôle du comportement, par oui ou non** (c'est lui qui juge le lot) :

1. Le porteur donne-t-il plus souvent le ballon à un joueur large quand M est haut que quand M est bas ?
2. Le donne-t-il plus souvent à un joueur large libre qu'à un joueur large marqué ?
3. Après une passe large reçue, des défenseurs quittent-ils le tiers axial (M baisse en 1 à 3 s) ?
4. Le ballon revient-il parfois dans l'axe ainsi rouvert ?
5. Le joueur large en position avancée centre-t-il, provoque-t-il ou combine-t-il, au lieu de rendre toujours le ballon en arrière ?
6. Les passes courtes dans l'axe restent-elles possibles quand la défense est étirée ?

Un « non » au contrôle 3 est le plus grave : le porteur croirait à un espace que le moteur ne libère pas. La règle resterait éteinte.

**À annoncer avant de coder** (effets possibles, aucun n'est un critère) :

- plus de passes longues, donc plus de ballons perdus et une réussite de passe un peu plus basse ;
- des centres et des corners peuvent apparaître, puisque le porteur sera plus souvent sur l'aile ;
- tirs, buts et penaltys peuvent bouger dans les deux sens : ils sont déjà trop hauts, et R218 ne les corrige pas ;
- une circulation d'une aile à l'autre sans progresser est possible : à surveiller avec (a) et (e).

## 6. Validation : situations S170 à S174

Tous les joueurs à 50, consignes au cran 3, sauf mention. Chaque scène a sa variante `sans-regle`. **Si une scène ne montre pas ce qu'elle annonce, on change ses positions, jamais le constat ni la valeur.**

| Scène | Mise en place (u ; v) | On doit voir | Sans la règle |
|---|---|---|---|
| **S170** bloc resserré | Porteur (60 ; 3), J à l'arrêt (66 ; 22), aucun adversaire à moins de 6 m de lui ; 8 adversaires de champ côté but, dont 6 à 11 m ou moins de l'axe | Note de la passe vers J plus haute de p × E, E = 0,0076, recalculé par le test ; les passes vers le tiers axial, les conduites et le tir gardent leur note (la temporisation peut monter : R218, 5) | E absent, note de R140 |
| **S171** bloc étiré | S170, avec 2 des 8 dans l'axe | E = 0,0025, le tiers de S170 | E absent |
| **S172**, **l'autre bouge** | S170, un des deux défenseurs hors de l'axe court de 6 m à 2 m de J, en restant côté but | Aux décisions successives, E reste à 0,0076 jusqu'à 4 m, puis descend jusqu'à 0,0038 à 2 m | E absent |
| **S173** même aile | S170, porteur en (60 ; 15) ; variante (60 ; −15) | E = 0 ; dans la variante, E = 0,0076 (renversement) | E absent |
| **S174**, **l'autre bouge** | Passe vers J imposée, bloc adverse libre de ses mouvements | Le bloc coulisse vers J : M plus bas 2 s après la réception | Même mouvement : la règle ne touche pas la défense |

**Tests de sens** :

1. lot éteint : empreintes d'avant au bit près (graine 42 sans option : `6adb.4c65.52ef`) ; R140 ou R141 éteinte : R218 sans effet ;
2. un défenseur rapproché de J, sans changer de tiers ni passer côté but, n'augmente jamais E ; un défenseur côté but passé de l'aile à l'axe, à plus de 4 m de J, ne le baisse jamais ;
3. `etirement.part` = 0 : même match que règle éteinte ; E ≤ `etirement.part` × `menace.max`, toujours ;
4. v changé en −v, équipes échangées, terrain retourné : mêmes valeurs ; même graine : même match ;
5. les valeurs V_n de R164 sont identiques, règle allumée ou éteinte, sur une même photo.

## 7. Ordre de travail et critères de fin

1. Compteurs \* d'abord, lot éteint. **Le compteur (b) dit quelle option bat la passe large, et par quoi.** Le compteur (d) dit si le bloc s'étire vraiment. Si (d) dit non, on s'arrête et on le rapporte : le défaut est dans le coulissement, pas dans le porteur.
2. R218, S170 à S174, tests de sens.
3. Mesures avant/après sur 20 graines ; puis avec le lot 16 allumé, s'il est retenu.

**Fini quand** : scènes et tests passent ; le tableau de la section 5 est rempli ; les six contrôles ont leur oui ou leur non, même mauvais ; 0,47 n'a pas été changé pour rapprocher un chiffre.

**Pour Raphaël** : regarder S170 puis S171. Même porteur, même ailier libre : la passe vers lui gagne plus de valeur quand la défense est groupée dans l'axe que quand elle est déjà étalée. Puis S174 : quand l'ailier reçoit, les défenseurs de l'axe doivent glisser vers lui.

## 8. Ce que le joueur voit, clubs adverses, exemples, cas limites

**Ce que le joueur voit** : face à un bloc groupé, le ballon part plus souvent vers l'ailier ou le latéral libre, le bloc glisse, l'axe s'ouvre. Jamais E, M ni une chance de but.

**Clubs adverses** : même règle, mêmes conditions, dans les deux sens, à partir des seules positions visibles.

**Exemples chiffrés**

1. *Courant.* Bloc adverse groupé, six défenseurs sur huit dans l'axe, ailier libre à 22 m de l'axe : la passe gagne 0,0056. Si elle perdait de 0,004, elle est maintenant choisie (hors hasard de décision) ; si elle perdait de 0,0127, elle ne l'est toujours pas.
2. *Limite.* L'ailier a un défenseur à 1 m : la passe ne gagne que 0,0014. Le porteur joue ailleurs, sauf si les options se valaient déjà.
3. *Le joueur se trompe.* Il place presque tous ses joueurs sur les ailes pour « étirer ». Le ballon va large et le bloc glisse, mais personne n'est dans l'axe pour en profiter. La règle ne vérifie pas qu'un partenaire peut utiliser l'espace (L17-6), et aucun message ne le lui dit.

**Cas limites**

1. |lv| = ℓ/6 exactement : tiers axial, E = 0.
2. Aucun adversaire côté but de L : M = 0. L'espace devant J est déjà compté par R175.
3. Un seul adversaire côté but, dans l'axe : M = 1. Voulu : s'il part, il ne reste que le gardien.
4. Équipe adverse à dix : M est une part, rien à adapter.
5. L près de la ligne de but : C est devant le but, B(C) approche 0,0625 ; E reste sous 0,029.
6. J hors-jeu : la passe n'est pas une option (R37), donc pas de E.

## 9. Hors périmètre

- **Supériorité numérique sur un côté** (C1) : appels et dédoublements, une autre règle.
- **Passe du latéral à son ailier sur la même aile** : E = 0 par construction. Si elle manque aussi, c'est R175 ou les appels qu'il faut regarder.
- **Faire coulisser le bloc dans Π** : le porteur imaginerait la défense déplacée, et la suite de R164 compterait l'espace sans valeur ajoutée. Plus fidèle, plus coûteux, à étudier si R218 convainc par le sens mais pas par l'ampleur.
- Coulissement du bloc (R21, R150), rôles d'ailier, décision de centrer, tirs et buts trop nombreux, penaltys (lot 16).

## 10. Points sans source et questions pour la Recherche

| N° | Point sans source |
|---|---|
| L17-1 | `etirement.part` = 0,47 : un rapport mesuré sur des tirs, appliqué à l'espace libéré dans l'axe |
| L17-2 | Le produit des facteurs : aucune source ne dit comment la liberté du receveur et le resserrement se combinent |
| L17-3 | La part de défenseurs dans le tiers axial comme estimation de ceux qui se déplaceront |
| L17-4 | Le tiers central (11,33 m) comme définition de « resserré », et le changement de tiers comme définition d'une passe qui étire |
| L17-5 | Aucun recouvrement supposé entre E et la suite de R164 |
| L17-6 | L'espace rouvert vaut même sans partenaire placé pour l'utiliser |

Questions, par ordre d'utilité :

1. **Ampleur** : de combien un bloc se déplace-t-il ou s'élargit-il quand le ballon arrive sur l'aile ? (L17-3)
2. **Utilité** : une attaque passée par l'aile puis revenue dans l'axe finit-elle plus souvent en tir ? (L17-1, L17-5)
3. **Direction des passes** : quelle part va vers un joueur large, selon la hauteur du bloc adverse ? La fiche 07 ne l'a pas trouvée ; Wyscout 2017-18 (licence vérifiée, fiche 06) permettrait peut-être le calcul.
4. Recontrôler les 70 % de la fiche 07 (fait 5) sur la page d'origine.

StatsBomb Open Data reste exclu (licence).

## À VALIDER PAR RAPHAËL

**A. Tous les porteurs doivent-ils chercher l'aile face à un bloc groupé, ou seulement ceux d'une équipe réglée pour jouer large ?** Le doc prévoit un réglage « largeur » (chapitre 6, « Progression »), mais ne dit pas s'il change aussi le choix des passes. Aujourd'hui, il n'écarte que les joueurs (R25).

- **Option proposée** : tous, de la même façon. Étirer une défense groupée est un principe commun du football. Ta tactique garde son effet par le placement : des joueurs plus écartés sont plus souvent libres, donc plus souvent servis.
- Autre option : le réglage « largeur » augmente ou diminue aussi cette valeur. Le prix : un réglage à deux effets, et une valeur de plus à inventer sans source.
