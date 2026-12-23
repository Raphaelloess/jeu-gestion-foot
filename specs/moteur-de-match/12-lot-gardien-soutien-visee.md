# Lot 12 « gardien, visée, soutien » : le gardien réagit au ballon, le tireur vise un tiers du but, les milieux accompagnent et arrivent (R186 à R192)

SOURCE : audit de réalisme n° 3 (`memoire/seances/2026-12-22-audit-3/qualite-realisme.md`, C1 à C6, §3, §4) ; `recherche/tactique/10-tir-et-gardien.md`, `12-tete-tir-de-premiere-gardien-coups-de-pied-arretes.md` (G1, G2, P3), `06-dribbler-tirer-de-loin.md` (S1 à S4), `08-comportements-defense-attaque.md` (sujets 7 et 8 : A6, A11, A12, A13, A14) ; `recherche/statistiques/05-table-de-reference-du-moteur.md` (L1 à L33) ; chapitre 6 (« Rôles » : seize curseurs) et chapitre 7 (« Appels », « Gardien », « Exécution ») du doc. Règles voisines : specs 01 (R20 à R28, R33), 05 (R131 à R139), 08 (R158, R159, R162, R163), 09 (R164, R165), 11 (R174, R175, R179, R185).

CE QUE LE JOUEUR CHERCHE À FAIRE : que son gardien arrête les tirs lointains qu'il voit partir, que ses tireurs visent un côté et non un point au centimètre, et que ses milieux accompagnent l'attaque, se montrent entre les lignes et arrivent lancés dans la surface.

Écrit le 2026-12-22 par `design-tactique`. Spécification seulement : rien n'est codé ni mesuré. **Aucun chiffre n'est visé.** Les nombres sont faits à la main ; le code fait foi au dernier chiffre.

## En bref, pour Raphaël

| Ce que l'audit a vu | Règle | En une phrase |
|---|---|---|
| 49 buts sur 77 : le gardien est parti du mauvais côté, même sur un tir de 23 m | **R186** | En jeu, le gardien ne devine plus : il attend la frappe et réagit au ballon. Le pari reste pour le penalty. |
| 310 tirs sur 310 au ras du sol, 90 % à 0,46 ou 1,3 m d'un poteau | **R187** | Le tireur choisit un tiers du but (gauche, centre, droite ; bas, milieu, haut), pas un point parfait. |
| Les milieux regardent l'attaque de loin | **R188** (`soutien`) | Un joueur distancé par l'action court pour la rattraper. |
| Aucune course de milieu vers la surface | **R189** (`entree_surface`) | Ballon près du but, un joueur de la deuxième ligne arrive lancé dans la surface. |
| `entre_les_lignes` n'a aucun effet | **R190** (`entre_les_lignes`) | Un joueur se montre entre la défense et le milieu adverses. |
| Deux autres curseurs sans effet | **R191** (`decrochage_profondeur`), **R192** (`interieur_largeur`) | Ils déplacent enfin la place du joueur. |

Sept interrupteurs éteints par défaut, une option `--avec-lot-12`, **une seule valeur nouvelle**. Les tirs de loin ne reçoivent **pas de règle propre** (section 4).

## 1. Diagnostic : trois lectures à corriger avant de coder

1. **« 63 % de tirs hors surface » mélange deux mesures.** Dans l'audit, 32 % des tirs partent de la surface, donc **68 % hors surface** (à comparer à 31,7 %, L4). Le **63 %** (193 sur 310) est la part des tirs venant de possessions qui n'entrent jamais dans la surface : il n'a pas de repère réel. Le compteur (d) sépare les deux.
2. **« Les 6 à 9 sont à 57 m » n'est pas un défaut des photos.** C'est une moyenne sur toutes les positions du ballon, relance comprise. Lu dans `base-442.json` (R21) : ballon à u = 85 (20 m du but), 7 et 8 ont leur place à u = 76,9, 8 m derrière le ballon, et 6 et 9 à u = 86,9. C'est un soutien normal. Ce qui manque : **le temps** (ils suivent à l'allure 0,7, soit 4,9 m/s, un ballon qui part à 10 m/s et plus) et **le mouvement** (rien ne les fait quitter cette place).
3. **On ne corrige donc pas les photos.** Elles appartiennent au joueur (chapitre 6) ; toutes les tactiques d'essai et les empreintes éteintes en dépendent, et un fichier modifié n'a pas d'interrupteur. Une équipe doit savoir accompagner quelle que soit la photo dessinée.

## 2. Comportements réels reproduits

| N° | Comportement réel | Source, fiabilité | Règle |
|---|---|---|---|
| K1 | Le départ 0,22 s avant la frappe est mesuré sur **penalty** : 11 m, ballon posé. | Frontiers 2018, 330 penaltys (fiche 10 §2) : **M**, penalty seulement | R186 |
| K2 | Même seul face à l'attaquant, le gardien reste le plus souvent **debout, en position** (172 cas sur 409, 42 %) ; il se couche dans les pieds dans 5 % des cas ; rester en position valait 11 points de mieux dans l'exemple de l'étude. | arXiv 2202.12259 (fiche 12, G1, G2) : **M** | R186 |
| K3 | Une fois la frappe partie, il réagit en 55 à 144 ms, puis plonge à 3 ou 4 m/s. | Fiche 10 §2 : **f** (déjà dans R135) | R186 |
| K4 | Qu'un gardien ne devine pas le côté d'un tir de 20 m. | **Sans source directe** (L12-1). Justification : K1 ne vaut que ballon posé ; K2 ; à 23 m, le ballon met 0,77 s à l'atteindre, bien plus que sa réaction. | R186 |
| K5 | La direction d'un tir se décrit par tiers (gauche, centre, droite : 42, 25, 33 % des penaltys cadrés), la hauteur aussi (bas, milieu, haut : 57, 30, 13 % ou 31, 36, 33 % selon l'étude). | Fiche 12, P3 : **M** ; fiche 10 (contradictions) : **f**. Ces parts ne sont **pas** des cibles. | R187 |
| K6 | La dispersion autour de la cible suit la vitesse, le pied et la surface de frappe. | J. Biomech. 2018 ; Frontiers 2024 (fiche 10 §1) : **M**, ballon posé | R187 garde R131, R132, R159 |
| K7 | Un tireur ne vise pas un point exact calculé sur la portée du gardien. | Fiche 10 §1 (qualitatif) ; taille de la zone visée : **sans source** (L12-2) | R187 |
| K8 | Les joueurs s'étagent à des hauteurs différentes ; un troisième joueur court dans l'espace libéré ; on part « tard ou de loin pour gagner en vitesse ». | Fiche 08, sujet 8 (A6, A12, A14) : **F** pour l'existence, aucune fréquence | R188, R189 |
| K9 | On se place entre les lignes ; un écart vertical laisse jouer à travers. | Fiche 08, sujets 2 et 4 (A2, A9) : **M** | R190 |
| K10 | Près de 75 % des buts marqués de hors surface viennent de milieux centraux ou offensifs. | The FA (fiche 06, S3) : **M**, saison non relevée | R189, R190 (sens) |
| K11 | Les joueurs larges tiennent la largeur pour étirer le bloc. | Fiche 08, sujet 7 (A11) : **F** | R190 (ils n'y vont pas) |

## 3. Les règles

**Notations** : celles des specs 05, 08 et 11. Repère de l'équipe en possession : u vers le but adverse, L = 105, ballon en (ub ; vb). s(cran) = (cran − 3) / 2. « Ligne » : `LigneDefensive`. « Limite » : la limite du hors-jeu moins `placement.marge_hors_jeu` (R26).

### Le tir

R186. **En jeu, le gardien réagit au ballon.** Allumée (sans effet sans R135 et R162). Pour tout tir du jeu ouvert :
1. Aucun départ avant la frappe, aucun côté deviné. Sa couverture est celle de **R135, 4** : τ = t_g − t_r, puis plongeon, puis pas chassés. t_r, v_p, r0, r_p viennent de ses attributs, inchangés.
2. De tout près (t_g ≤ t_r : environ 2,3 m à 23 m/s), il n'a pas le temps de réagir : il arrête ce qui touche son corps (C = r0), en posture basse s'il ferme (R138). C'est K2 : il bloque, il ne parie pas.
3. **Angle fermé** : pas d'anticipation non plus. Sa place (R157, R163) couvre déjà le premier poteau, et aucune source ne décrit un pari. La consigne proposait cette exception ; elle est écartée.
4. **Aucun tirage** : celui de R162 n'est plus fait. La ligne `tir` n'a plus de champ `lecture`.
5. **Chance exacte** (R133) : l'arrêt d'un nœud vaut 0 ou 1. **Chance estimée** : R158, points 1 à 3, sans le point 4. La réduction exacte (e) de `ModeleDuTir.SommeSiElleCompte` ne lit plus que la couverture « sur lui » (avec les trois, elle resterait exacte mais écarterait moins de nœuds).
- **Ce qui reste de R162** : son code, son interrupteur et ses trois valeurs (`gardien.depart_anticipe`, `lecture_lente`, `lecture_vive`), **réservés au penalty** (chantier 5), seule situation où ils ont une source. Le penalty n'existe pas encore : R186 allumée, R162 ne joue nulle part. L'attribut `anticipation` du gardien ne sert plus sur un tir ; il sert toujours à ses sorties (R57, R138, R139).
- Éteinte : R162. **Sans source** : L12-1.
- **Renvoi (2026-12-22)** : R202 (`15-lot-coups-de-pied-arretes-et-cartons.md`), allumée, crée le penalty et y rallume R162, même si R186 est allumée.
- **Renvoi (2026-12-22)** : R196 (`13-lot-gardien-au-tir.md`), allumée, ajoute à cette couverture le coût d'une course à contre-pied ; un gardien arrêté couvre comme ici.

R187. **Le tireur vise un tiers du but.** Allumée (sans effet sans R133 et R134 ; Décision seulement). Elle remplace les 81 points de R134 :
1. **Neuf zones** : trois colonnes de 2,44 m et trois bandes de 0,813 m (le but partagé en tiers : des données des Lois, pas des réglages). Trois vitesses, celles de R134.
2. **Dans une zone, il ne choisit pas le point** : trois points à parts égales. Largeurs : v = (7,32 / 9) × (k − 4), k de 0 à 8, soit 0 ; ±0,813 ; ±1,627 ; ±2,440 ; ±3,253. La colonne c (0 à 2) contient k = 3c, 3c + 1, 3c + 2. Hauteurs : 0,407 ; 1,220 ; 2,033.
3. **Valeur** d'une zone à une vitesse : la **moyenne** des chances (R133) de ses trois points. En entier : S = S₀ + S₁ + S₂ ; c = S / (3 × `UniteDesSommes`). Il choisit le plus grand S ; à égalité : la vitesse la plus forte, la bande la plus basse, la colonne de plus grand v.
4. **Le point** : si l'option tir est **retenue**, un tirage U du flux `decision`, après tous les bruits des notes : point n° partie entière(3U). Le geste TIRER porte `vise_but` et `vitesse` comme aujourd'hui : **la Physique ne change pas**. `p_estime` est la moyenne de la zone.
5. **L'erreur** autour du point : R131, R132, R159, E de R51, inchangés (K6). Le tireur connaît sa dispersion (C2-12), pas les réflexes du gardien (R158).
6. Partout où la chance d'un tir est lue (note, Qtir de R141 et R165, p0 de R113, S_k de R164), c'est la même fonction. Coût : 81 trajectoires de référence, comme aujourd'hui ; la réduction par seuil compare la somme des trois points à 3 × le seuil.
7. Tir forcé par une situation : paramètre `point_de_zone` (0 à 2) ; absent, 1 (le milieu de la zone), sans tirage.
- **Un tir raté vers le bas qui roule reste un tir qui roule** : c'est vrai aussi sur un terrain. Mais il ne vise plus la hauteur 0, où toute erreur vers le bas était gratuite.
- Éteinte : R134. **Sans source** : L12-2 (le tiers comme précision d'intention ; trois points à parts égales).

### Le soutien

**Communs à R188, R189 et R190.** Équipe en possession, ballon en jeu, hors mise en place. Exclus : gardien, porteur, membres de la ligne, joueur sans décision. Curseurs lus dans le rôle de la phase (`relance` ou `attaque_placee`), jamais dans `defense`. Jamais « le n° 8 » : le mieux placé.

R188. **Suivre l'action** (curseur `soutien`). Allumée : si la place visée du joueur est **devant** lui (u visé > u du joueur), il court à l'allure 1 quand elle est à plus de `placement.distance_sprint` × (5 − cran) / 4, au lieu de `placement.distance_sprint`. Cran 1 : 15 m (comme aujourd'hui) ; cran 3 : 7,5 m ; cran 5 : toujours. La place visée ne change pas, elle reste derrière le ballon si la photo l'y met.
- Éteinte : R28. **Sans source** : L12-3 (l'échelle).

R189. **Arriver de la deuxième ligne** (curseur `entree_surface`). Allumée, phase `attaque_placee`, un partenaire de champ **tient** le ballon à ub ≥ L − `tir.distance_max` (70), et la condition de R179 est fausse (sur l'aile, R179 décide seule) :
1. **Trois points** : (L − 11 ; 0), (L − 11 ; −9,16), (L − 11 ; +9,16) : hauteur du point de penalty, largeur de la surface de but (Lois du jeu). u plafonné à la limite.
2. **Le point** : la plus grande ouverture (R27, plafonnée à `passe.couloir_ouvert`) ; à égalité, celui que le coureur atteint le plus tôt, puis l'ordre ci-dessus.
3. **Le coureur** : parmi les joueurs **derrière le ballon** (u ≤ ub), à une course d'au plus `appel.course_max` × (cran − 1) / 4 du point (cran 1 : jamais ; cran 3 : 20 m ; cran 5 : 40 m), la plus courte durée de course ; à égalité, le plus petit numéro. **Un seul** à la fois.
4. Sa cible remplace R21 et R27 ; allure 1, motif `appel_surface`.
5. **Pas de va-et-vient** : le coureur et son point sont gardés tant que la condition tient, sauf si un autre point est plus ouvert d'au moins `placement.gain_min_demarquage`. Une fois lancé, il peut dépasser le ballon. Fin : la condition tombe, ou il reçoit le ballon.
- C'est le retard voulu : il part de derrière et arrive après les attaquants, face au but.
- Éteinte : rien. **Sans source** : L12-4 (un seul coureur, ces points, la distance).

R190. **Se montrer entre les lignes** (curseur `entre_les_lignes`). Allumée, phase `attaque_placee`, un partenaire de champ **tient** le ballon :
1. **La hauteur** u_I : le milieu entre la moyenne des u de la ligne défensive adverse et celle de sa ligne de milieu (R22, R90 ; joueurs de champ présents, positions de la photo). Rien si une des deux lignes est vide, si la défense n'est pas plus haute en u que le milieu, ou si u_I ≤ ub (le ballon y est déjà).
2. **Trois points** : (u_I ; −13,6), (u_I ; 0), (u_I ; +13,6), les centres des trois couloirs intérieurs (R20). Choix du point : R189, 2.
3. **Le joueur** : parmi ceux qui sont sous u_I (u < u_I) et dont la place de photo est dans un couloir intérieur (|v| ≤ 20,4 : les joueurs larges gardent la largeur, K11), même distance maximale, même départage que R189, 3, avec le curseur `entre_les_lignes`. Un seul.
4. **Équilibre** : s'il ne resterait, après R189 et R190, **aucun** joueur hors ligne, de couloir intérieur, derrière le ballon, R190 ne s'applique pas. R189 choisit toujours la première.
5. Sa cible remplace R21 et R27 ; allure de R28 (et R188) ; motif `entre_les_lignes`. Gardé comme R189, 5.
- De là, un milieu peut recevoir face au but et tirer de loin (K10) : c'est sa note qui décide, pas la règle.
- Éteinte : rien. **Sans source** : L12-5 (milieu exact entre les lignes, un seul joueur, l'équilibre à un).

R191. **Décrocher ou prendre la profondeur** (curseur `decrochage_profondeur`). Allumée : u de la photo += s(cran) × `placement.rayon_liberte_max` (8 m), après R25, avant R26. Cran 1 : 8 m plus bas ; cran 5 : 8 m plus haut. Ligne comprise. **Sans source** : L12-6 (l'ampleur).

R192. **Rentrer ou s'écarter** (curseur `interieur_largeur`). Allumée : |v| de la photo += s(cran) × `placement.rayon_liberte_max`, sans changer de côté (|v| borné entre 0 et 33) ; v = 0 : rien. Cran 1 : vers l'axe ; cran 5 : vers la touche. Même place dans l'ordre que R191. **Sans source** : L12-6.
- R191 et R192 **ne changent rien au match de base** (tous les crans à 3). Elles sont là pour la règle d'or : un curseur proposé au joueur a un effet.

**Ordre dans `Cibles`, équipe en possession** : R21, R25, R191, R192, R26, R179, R189, R190, sinon R27 ; puis R28 et R188. **Hasard** : R186 retire un tirage par tir ; R187 en ajoute un par tir décidé ; les autres, aucun. **Miroir** : tout est écrit dans le repère de l'équipe.

## 4. Les tirs hors surface : pas de règle propre

Ils sont trop nombreux parce que **le tir de loin est surestimé** et parce que **rien d'autre n'est offert** :
- **R186 retire la surestimation.** Tir de 23 m (S132), nœud central : le tireur croyait marquer 0,29 × 0,674 = **0,195** grâce au pari perdu du gardien ; il lit maintenant **0**. L'audit le montre : à p ≈ 0,07, un tir bat déjà une passe (0,01 à 0,02).
- **R187** retire le point parfait du coin (S134 : 0,605 → 0,20 au nœud central).
- **R188 à R190** offrent une passe vers la surface ou entre les lignes. R164, R174 et R175 (lots 9 et 11) leur donnent leur valeur : aucune règle de valeur de plus.

Une pénalité de distance, un plafond de tirs ou un bonus à la passe seraient des réglages vers un chiffre : **refusés**. Si le tir hors surface reste au-dessus de la moitié des tirs après L3, le signal de défaut de la fiche 06 est allumé : on ouvre un diagnostic, dans l'ordre (1) valeur de la passe vers le coureur de R189, (2) défenseur qui ferme à la réception (audit, C5), (3) dispersion ballon vivant (R185).

**Risque inverse, à annoncer** : R186 allumée, presque tout tir cadré de plus de 20 m, vu et non contré, est arrêté. Le réel en marque 4,2 %. Si le moteur tombe près de 0, les causes à chercher sont des manques connus : gardien masqué par un joueur, ballon relâché, courbe. Jamais les réflexes.

**Tirs cadrés (59 %, réel 35 à 41 %) : ce lot ne promet pas de les corriger.** R187 éloigne une partie des visées du poteau, donc la part cadrée peut même **monter**, avec plus d'arrêts. La vraie cause probable est la dispersion mesurée ballon posé (audit, C3) : la Recherche a cherché et n'a rien trouvé (fiche 12, question 2). À VALIDER B.

## 5. Données

| Nom dans `agents.json` | Valeur | Unité | Justification | Contrôle |
|---|---|---|---|---|
| `appel.course_max` | 40 | m | Course la plus longue au cran 5. Au cran 3 : 20 m, soit 3,7 s pour un joueur à 50 (7 m/s, 4 m/s²), une action et non une traversée du terrain. **SANS SOURCE, L12-4** | > 0 |

Réemployées : `placement.distance_sprint`, `placement.rayon_liberte_max`, `placement.gain_min_demarquage`, `placement.marge_hors_jeu`, `passe.couloir_ouvert`, `tir.distance_max`. `tir.marge_min` et `tir.nombre_de_points` restent chargées pour l'état éteint. Le motif `entre_les_lignes` s'ajoute à `ListeDActions`. Mémoire de R189 et R190 : (coureur, point) par équipe, vidée à chaque période et à chaque perte de balle. Tout est caché au joueur.

| Règle | Propriété | Clé `regles_allumees` | Exige (sinon sans effet) | Agent |
|---|---|---|---|---|
| R186 | `AvecGardienQuiReagit` | `gardien_qui_reagit` | R135, R162 | `tech-moteur-physique` |
| R187 | `AvecViseeParZone` | `visee_par_zone` | R133, R134 | `tech-moteur-ia` (et `ModeleDuTir`) |
| R188 | `AvecSoutien` | `soutien` | — | `tech-moteur-ia` |
| R189 | `AvecArriveeDeLaDeuxiemeLigne` | `arrivee_deuxieme_ligne` | — | `tech-moteur-ia` |
| R190 | `AvecEntreLesLignes` | `entre_les_lignes` | — | `tech-moteur-ia` |
| R191 | `AvecDecrochageOuProfondeur` | `decrochage_ou_profondeur` | — | `tech-moteur-ia` |
| R192 | `AvecInterieurOuLargeur` | `interieur_ou_largeur` | — | `tech-moteur-ia` |

**Option** `--avec-lot-12` : les sept. Refusée sans les huit options `--avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic --avec-valeur-de-la-possession --avec-contacts-et-duels --avec-jeu-ouvert`, avec la commande entière dans le message. `--avec-sortie-gardee` n'est pas exigée (R161 est hors groupe, à récrire). `match`, `rejouer` et `lot --differencie` l'acceptent ; un test le vérifie. Le programme `mesure_valeur_de_la_possession` accepte chaque règle séparément.

**Curseurs lus (R88)** : règle allumée, son curseur quitte la liste des « non lus » pour `relance` et `attaque_placee` (R189 et R190 : `attaque_placee` seulement) ; dans `defense`, il y reste. Éteinte : l'en-tête d'aujourd'hui, au bit près.

## 6. Compteurs et auto-évaluation

Hors journal, bloc « Lot 12 (R186 à R192) » :
- (a) **Gardien** : arrêts et buts sur tirs cadrés par bande de distance (0-6, 6-12, 12-18, 18-25, 25 m et plus) ; cas t_g ≤ t_r.
- (b) **Visée** : zones choisies (3 × 3) et vitesse ; p estimé contre buts, par tranche (à ne pas casser : l'audit la trouve juste) ; non cadrés à côté, au-dessus.
- (c) **Soutien** : pas en R188, courses R189 et R190 (nombre, durée, part terminée par une réception, par un tir) ; coéquipiers dans la surface au moment du tir (audit : 0,3).
- (d) **Tirs** : part hors surface **et**, à part, tirs de possessions jamais entrées dans la surface ; tirs, réceptions à moins de 25 m et temps à moins de 25 m, par numéro.
- (e) Ballons perdus pendant une course R189 ou R190, et tirs adverses dans les 15 s : le prix de ces courses.

**Après coup, par équipe et par match ; on compare, on ne règle rien.**

| Mesure (table 05) | Réel | Audit 3 | Si l'écart reste, chercher dans |
|---|---|---|---|
| L1 tirs | 11,5 à 14 | 38,8 | (c), valeur des passes (R164, R174) |
| L2 part cadrée | 35 à 41 % | 59 % | R185, dispersion ballon vivant ; pas R187 |
| L3 buts | 1,2 à 1,5 | 9,6 | (a), puis occasions franches (audit, C4) |
| L4 buts par tir dans la surface | 14,7 % | 51 % | défense à la réception (C5), (a) |
| L4 buts par tir hors surface | 4,2 % | 12,4 % | (a) ; si près de 0 : gardien masqué, relâché |
| L4, L5 part des tirs hors surface | 31,7 à 38 % | 68 % | section 4 |
| L8 passes par possession | 2,8 à 5,1 | 3,1 avant un tir (autre mesure) | R164, R190 |
| L11 réussite des passes | 77 à 86 % | 80 à 82 % | à ne pas casser |
| L28 distance des tirs (contredit) | 13,6 à 16,1 m | 20,2 m | comme L5 |
| L30 possessions finissant en tir | 8,8 à 9,8 % | 22,8 % | C5, (c) |

Sans repère, donc regardés sans verdict : tirs par poste, tirs contrés, joueurs dans la surface, zones visées.

## 7. Validation : situations S132 à S139

Repère : A attaque vers u = 105, positions (u ; v), journal y = −v. Attributs 50, taille 180, crans 3, toutes les règles précédentes allumées. Chaque scène a sa variante `sans-regle`. **Si une scène ne montre pas ce qu'elle annonce, on change ses positions, jamais le constat ni une valeur.** Gardien type : t_r 0,0995 s, v_p 3,5 m/s, r0 0,90 m, r_p 1,91 m, plongeon fini en 0,289 s.

**S132 « il voit partir le tir de loin » (R186).** A10 en (82 ; 0), à 23 m ; B1 en (99,5 ; 0). TIRER forcé vers (v = +3,16 ; h = 0), 23 m/s, z1 = z2 = 0. Dans le plan du gardien : t_g = 0,768 s, ballon à 2,40 m de lui et 0,46 m de haut, Δ = **2,46 m**.
- Allumée : C = 1,91 + 3 × (0,768 − 0,0995 − 0,289) = **3,05 m : arrêté**, toujours, sans champ `lecture`.
- `sans-regle`, lecture imposée « mauvais » : C = **2,39 m : but**.

**S133 « à bout portant, il bloque » (R186).** A9 en (97,5 ; 0), B1 en (99,5 ; 0) en `fermeture_gardien` au pas de la frappe (centre à 0,5 m). 23 m/s, z1 = z2 = 0, visée à h = 0,407 : t_g ≈ 0,09 s < t_r, C = 0,90 m.
- v = +2,440 : Δ = 0,73 m : **arrêté** par le corps. `exterieur`, v = +3,253 : Δ = 0,93 m : **but**.

**S134 « il vise un côté, pas un point » (R187).** A10 en (89 ; 0), libre ; B1 en (99,5 ; 0). Zone basse droite à 23 m/s, nœud central :

| Point | Δ | Arrêt estimé (R158) | But estimé |
|---|---|---|---|
| +1,627 | sous C₀ | 1 | 0 |
| +2,440 | 1,66 m (C₀ 1,86) | 1 | 0 |
| +3,253 | 2,18 m (C₀ 1,87 ; C₁ 2,39) | 0,395 | 0,605 |

- La zone vaut **0,20** à ce nœud, et non 0,605. Sur 300 graines, les trois points sortent chacun environ une fois sur trois ; jamais de `vise_but` à h = 0.
- `gardien-decale` : B1 en (99,5 ; +1,5) : la zone choisie est du côté v < 0 ou au centre, jamais à droite.

**S135 « il suit l'action » (R188 ; l'autre bouge).** A10 porteur, déplacé de (70 ; 0) à (85 ; 0) à 5 m/s (3 s). A8 libre, arrêté en (55 ; −8), `rayon_liberte` au cran 1. Sa place va de (66,4 ; −8) à (76,9 ; −8).
- `sans-regle` : allure 0,7 ; à 3 s il est vers u = 66,7, à 10 m de sa place. Allumée : allure 1 jusqu'à 7,5 m d'elle ; à 3 s, vers u = 69,9, soit **environ 3 m de mieux**. `cran-1` : comme `sans-regle`. `cran-5` : allure 1 jusqu'au bout.

**S136 « il arrive dans la surface » (R189).** A10 tient le ballon en (85 ; 0), figé. A8 en (77 ; −8), A7 en (77 ; 8), tous deux à la photo. B4 (93 ; 0), B2 (92 ; 7), B5 (95 ; 22), figés, gardien B1. Limite : u = 94.
- L'axe et la droite sont fermés ; le point (94 ; −9,16) est ouvert. A8 est à 17,0 m (≤ 20), A7 à 24,2 m : **A8 part**, allure 1, motif `appel_surface`, arrivée en 3,3 s environ. A7 reste.
- `cran-1` pour A8 : personne. `aile` : ballon en (92 ; 28) : R179 seule. `il-le-suit` (l'autre bouge) : B7 libre part de (80 ; −9) vers (94 ; −9,16) : A8 change de point au plus quand un autre est plus ouvert d'au moins 1 m ; jamais deux changements en moins de 5 pas.

**S137 « entre les lignes » (R190).** A4 tient le ballon en (60 ; 0), figé. Ligne B2 à B5 en u = 85 ; milieu en (70 ; 20), (70 ; 0), (70 ; −7) et (70 ; −20). A7 et A8 à leur place (59,4 ; ±8), A6 et A9 en (69,4 ; ±26). u_I = **77,5**.
- L'axe et la gauche sont fermés, (77,5 ; +13,6) est ouvert. A7 en est à 18,9 m : il y va, motif `entre_les_lignes`. **A8 reste** derrière le ballon (un seul joueur), A6 et A9 restent larges.
- `seul` : A8 retiré : A7 reste aussi (équilibre, point 4).
- `ballon-passe` : ballon en (80 ; 0) : la règle ne joue pas. `cran-1` : personne.

**S138 « les deux curseurs » (R191, R192).** Ballon en (65,6 ; 0). Place de A8 aux crans 1, 3, 5 de `decrochage_profondeur` : u = 55,4 ; 63,4 ; 71,4. De `interieur_largeur` : v = 0 ; −8 ; −16. `defense` seul modifié : aucun effet.

**S139 « les scènes d'avant tiennent »** : S85, S108, S122, S123, S127 rejouées avec le lot. S83, S103 et S107 gardent R186 et R187 éteintes : leurs constats décrivent les candidats de R134 et la lecture de R162. Un constat perdu est expliqué par ablation avant tout code de plus.

**Tests de sens** :
1. Tout éteint : les empreintes du LISEZMOI du jour, au bit près, pour chaque groupe d'options. S01 à S131 inchangées. Aucun test affaibli.
2. Chaque interrupteur seul ne change que ce qu'il nomme ; R186 sans R162, R187 sans R134 : aucune différence. R191 et R192 seules, sur `base` : **empreinte de match identique**.
3. R186 : à tir égal, ne couvre jamais moins que R162 « mauvais », jamais plus que « bon ». Test exact des 196 nœuds (S83) rejoué.
4. R187 : la Physique, à point et tirages imposés, donne l'issue comptée ; approcher un contreur de la zone ne fait jamais monter sa valeur ; mêmes notes avec et sans réductions.
5. R189, R190 : jamais un membre de la ligne, jamais le porteur, jamais au-delà de la limite, jamais deux joueurs pour une règle, jamais le même joueur pour les deux.
6. Monter un cran de `soutien`, `entree_surface` ou `entre_les_lignes` ne fait jamais baisser l'allure ni sortir un joueur des candidats.
7. Miroir des deux équipes ; deux photos identiques, même match.

## 8. Ordre de travail et critères de fin

1. **Code** : R186 (`tech-moteur-physique`), puis R187, puis R188 à R192 (`tech-moteur-ia`). `ModeleDuTir.cs` est partagé : pas deux agents dessus en même temps.
2. **Mesure cumulée**, `base` et `differencie`, mêmes graines que l'audit (3, 7, 11, 12) puis 20 graines : L0 = toutes les options d'avant ; L1 = + R186 ; L2 = + R187 ; L3 = + R188 à R190. Puis L3 sans chacune.
3. **Textes** à récrire dans la même tâche : en-têtes de `ModeleDuTir.cs` (R134, R162), `TirEtGardien.cs` (ordre des tirages), `Placement.cs`, `CurseursLus` et LISEZMOI ; `specs/modele-de-donnees.md` (cinq curseurs « non lus », motif, valeur, clés) par `design-technique`.

**Fini quand** :
- `cd jeu && ./simu verifier` est vert en entier et S132 à S139 montrent leurs constats ;
- L0 à L3 sont dans le LISEZMOI avec les intervalles à 95 % ;
- le contrôleur de réalisme répond par oui ou non sur deux matchs : le gardien attend-il la frappe ? les tirs partent-ils à des hauteurs variées ? un milieu arrive-t-il lancé dans la surface ? un milieu tire-t-il de loin ? reste-t-il quelqu'un derrière le ballon ?
- chaque couloir encore dépassé a **une cause nommée**.

## 9. Ce que le joueur voit, ce que font les clubs adverses

Aucune vérité affichée. Cinq curseurs du chapitre 6, muets jusqu'ici, agissent quand le lot est allumé ; dans l'éditeur, ils ne doivent être annoncés actifs qu'à ce moment. En visionneuse : le gardien immobile jusqu'à la frappe puis qui plonge, des tirs à toutes les hauteurs, un milieu qui rattrape l'action, un autre entre les lignes. Les clubs adverses suivent les mêmes règles, sur la même photo, et leurs curseurs sont lus de la même façon.

## 10. Trois exemples

1. **Cas courant (S132)** : un tir de 23 m dans le petit filet, bien vu. Hier, 29 fois sur 100 le gardien partait à l'envers et prenait but. Demain, il l'arrête.
2. **Cas limite (S136)** : le coureur part de 17 m et arrive en 3,3 s. Si A10 tire avant, la course n'a servi à rien : c'est le vrai prix d'un appel tardif.
3. **Le joueur se trompe** : il met `entree_surface` et `entre_les_lignes` au cran 5 pour ses deux milieux centraux. L'un court à la surface, l'autre reste (équilibre) ; mais sur chaque perte de balle, un seul milieu protège sa défense. Il voulait plus de buts, il ouvre aussi les contres (compteur (e)).

## 11. Cas limites

- Pas de gardien, ou gardien figé : aucun arrêt (R135). Tireur passé derrière le gardien : but s'il cadre.
- R187 : une vitesse ou un point sans direction compte 0 dans la moyenne. Toutes les zones à 0 : ordre fixe ; la note, presque nulle, laisse passer les autres options.
- R189 : moins de deux adversaires : pas de limite de hors-jeu ; deux points confondus après plafonnement : impossible (v différents). Aucun candidat : personne.
- R190 : adversaire réduit à une ligne : la règle ne joue pas. Coureur de R179 : déjà pris, exclu.
- Le joueur choisi reçoit le ballon : il devient porteur, l'appel est effacé, un autre peut partir au pas suivant.
- R191, R192 : la cible reste bornée au terrain et au hors-jeu ; un joueur « posté » par une situation n'est pas déplacé.

## 12. Hors périmètre

Penalty (chantier 5, où R162 servira). Gardien masqué, ballon relâché, corner sur arrêt (audit : 33 arrêts captés sur 33 dans une graine). Courbe, lob. Tête au but (R178) et première touche (R185). **Défenseur qui ferme à la réception (audit, C5)** : cause réelle de la conversion dans la surface, non traitée ici ; à spécifier ensuite. Présence minimale dans la surface, règles d'occupation, liens (chapitre 6). Budget de complexité.

## 13. Points sans source et questions pour la Recherche

- **L12-1** gardien qui ne devine pas en jeu ouvert. **L12-2** visée par tiers, trois points à parts égales. **L12-3** échelle de `soutien`. **L12-4** un seul coureur, points, 40 m. **L12-5** milieu entre les lignes, équilibre à un. **L12-6** 8 m de décalage.
1. Départ du gardien par rapport à la frappe **en jeu ouvert**, selon la distance (question (ii) de la spec 08, toujours sans réponse).
2. Où les tirs du jeu ouvert franchissent-ils la ligne (neuf zones), dans et hors surface ? Calculable sur Wyscout (CC BY 4.0) si les étiquettes de zone du but y sont.
3. Part des tirs et des buts par poste (question 7 de la spec 11).
4. Nombre de joueurs dans la surface au moment d'un tir ; durée et longueur des courses de milieux vers la surface.
5. Dispersion d'un tir en jeu (question 2 de la spec 11) : la fiche 12 n'a rien trouvé.

## À VALIDER PAR RAPHAËL

A. **R162 est mise en réserve pour le penalty** : tu l'avais dans le lot de corrections ; elle appliquait à tous les tirs une mesure faite sur penalty. *Proposition* : oui.
B. **Les tirs cadrés resteront probablement trop nombreux**, faute de source sur un ballon en mouvement. *Proposition* : garder la dispersion mesurée et le dire ; *autre choix* : accepter une hypothèse sans source, marquée comme telle, par R185.
C. **Au cran 3, un milieu quitte ta photo** pour la surface ou entre les lignes. Au cran 1, il ne la quitte jamais. *Proposition* : garder ; sans cela, la tactique de base ne montre rien.
D. **Ces curseurs arrivent plus tôt que prévu** (le doc les rangeait à l'étape 3, « Appels et règles d'occupation »). *Proposition* : oui, un curseur à la fois, chacun avec son interrupteur.
