# Lot 11 « jeu ouvert » : recevoir n'est pas garder, l'espace vaut, le centre vise quelqu'un, le porteur lancé est arrêté, on tacle sur la situation (R174 à R185)

SOURCE : audit de réalisme n° 2 (`memoire/seances/2026-12-22-audit-2/qualite-realisme.md`, défauts 1 à 5 et 8) ; `recherche/tactique/08-comportements-defense-attaque.md` (A1 à A24), `11-valeur-de-la-possession.md`, `06-dribbler-tirer-de-loin.md`, `05-jeu-de-tete-tacle-compensation.md` (T1, T2, C1, C2, H1, H5), `04-proteger-l-axe.md` (G1 à G3) ; `recherche/statistiques/04-passes-controles-choix.md` (P5), `05-table-de-reference-du-moteur.md` (« L1 » à « L33 ») ; chapitres 6 et 7 du doc. Règles voisines : specs 01 (R27, R80 à R84, R102, R106, R110, R115), 06 (R140 à R148), 07 (R151 à R156), 08 (R160), 09 (R164 à R169, DP1 à DP5), 10 (R170 à R173).

CE QUE LE JOUEUR CHERCHE À FAIRE : que son équipe joue avec tout le monde (le milieu libre, l'ailier large, le relais en retrait), qu'elle centre quand la surface est occupée, et que sa défense arrête un porteur lancé au lieu de l'accompagner.

Écrit le 2026-12-22 par `design-tactique`. Spécification seulement : rien n'est codé, rien n'a été mesuré ici. **Aucun chiffre n'est visé.** Aucun programme de calcul séparé : les nombres ci-dessous sont faits à la main.

## En bref, pour Raphaël

| Ce que l'audit a vu | La cause lue dans le code | Règle |
|---|---|---|
| Tout passe par les attaquants 10 et 11 | Un attaquant marqué de près « vaut » autant qu'un attaquant seul : la valeur de fond d'un lieu ne lit que la distance au but | **R174** : recevoir n'est pas garder |
| Ailiers et milieux libres jamais servis | L'espace devant un joueur libre ne compte que s'il finit en tir | **R175** : l'espace devant vaut le terrain gagné |
| On conduit dans un défenseur sans que cela coûte | La prévision s'arrête au choc | **R176** : ce qui suit le choc compte |
| Jamais de centre | Il vise un point fixe, vaut une remise de la tête, et la tête au but n'existe pas | **R177** (viser un partenaire), **R178** (tête au but), **R179** (attaquer la surface) |
| Un défenseur central traverse 57 m sans duel | Celui qui retarde recule aussi vite que le porteur ; dépassé, personne d'autre ne sort | **R180** (retarder, c'est ralentir), **R181** (le suivant sort) |
| La forte fait 3,6 fois plus de fautes | On ne tacle que si l'on est assez fort pour gagner : le faible ne tacle presque jamais | **R182** (juger la situation), **R183** (la faute est à celui qui est en retard), **R184** (le dernier doit engager) |
| Trop de tirs cadrés dès la réception | Le tir pris 0,2 s après le contrôle est aussi précis qu'un ballon posé | **R185**, réservée : la Recherche d'abord |

Douze interrupteurs, éteints par défaut. L'option `--avec-jeu-ouvert` les allume, sauf R178 et R185 tant que leurs valeurs ne sont pas sourcées. **R164 est gardée**, mais elle ne se juge qu'en dernier (section 1.2).

## 1. Pourquoi : ce que dit le code

« Lu » : lu dans le code ou les données. « Déduit » : conséquence probable, non isolée par un essai ; l'ordre de mesure (section 7) sert à la confirmer.

### 1.1 Défaut 1 : les attaquants 10 et 11 monopolisent le ballon

- **Valeur du lieu, cause principale (lu ; effet déduit).** `LaValeurLue` rend Q = max(Qtir ; Qcourse ; B). B (`CarteDeFond`) ne lit que la distance au but, et c'est un **plancher** : un attaquant dos au but avec un défenseur à 1,4 m reçoit la même valeur B que s'il était seul. À 22 m, B = 0,0400 ; un milieu libre à 39,6 m, 0,0260. Le marquage ne coûte que 0,2 × pression dans la réussite de la **passe**, rien ensuite.
- **L'espace (lu).** `CourseLibre` rend la chance de **tir** au bout de la course, et 0 si ce bout est à plus de 35 m. L'ailier à 40 m avec 6 m libres ne gagne donc rien. La course est toujours cherchée vers le but, jamais le long de la touche.
- **Placement (lu).** `base-442.json` : ballon au milieu du camp adverse, 10 et 11 sont en (83 ; ±8), 7 et 8 en (63 ; ±8), 6 et 9 en (73 ; ±26). Les relais existent. Le placement n'explique pas qu'ils soient ignorés ; il explique que la surface soit vide de milieux et d'ailiers (99 m pour 10 et 11 seuls) : R179.
- **Vision (lu).** `PartenairesVus` garde les N plus proches (6 à 50, 8 à 80), à moins de 40 m (55 m). Ce n'est pas la cause : 7, 8 et l'ailier du côté sont presque toujours vus. Elle exclut seulement l'ailier opposé (56 m entre 5 et 6) : le renversement passe par un relais, ce qui est R164.
- **Démarquage (lu).** `SeDemarquer` ouvre la ligne de passe dans un rayon de 4 m (cran 3), pour tous, pareil. Il ne favorise pas 10 et 11.

### 1.2 Défaut 2 : trop de tirs et de buts, et le sort de R164

- **Le tir est déjà comparé à la meilleure suite** : R49 prend la plus haute note, R169 a retiré « le même tir plus tard ». Ajouter une règle « le tir doit battre… » compterait la suite deux fois. Le défaut est dans **la valeur des suites** (1.1) et dans **la facilité d'arriver** (1.4).
- **Pourquoi R164 fait remonter les buts** (LISEZMOI : 29,7 → 48,3 pour A ; tirs à moins de 6 m 335 → 656 ; nombre de tirs presque inchangé). Elle fait ce qu'on lui demande : refuser un tir moyen pour une suite meilleure. Mais (a) cette suite est surestimée : le receveur imaginé, même marqué, vaut au moins B, on garde le maximum de plusieurs estimations, et la défense imaginée ne bouge presque pas ; (b) la défense réelle ne punit pas : l'attaquant avance jusqu'à 4 m du but sans être taclé. Le « un coup de plus » réussit donc trop souvent (déduit).
- **Décision : R164 reste.** C'est elle qui porte le recyclage (P1 : xT, VAEP). Sans elle, rien ne donne de valeur à une passe en retrait. Elle lit désormais R174 et R175 à chaque coup, reçoit le centre comme suite (R177), et s'allume **en dernier**. On la juge sur sa prévision (compteur (b), section 5), pas sur les buts. Si les tirs à bout portant restent nombreux après R180 à R184, la cause est cherchée dans la défense et le gardien.
- **« 80 % des tirs dès la réception » n'est pas un défaut prouvé** : aucune source ne donne la part réelle. Ce qui est faux, c'est la précision (59 à 71 % de cadrés, L2 : 35 à 41 %). La dispersion vient de mesures **ballon posé** (fiche 10) : R185.

### 1.3 Défauts 3 et 4 : circulation, centres

- **Circulation.** B monte d'environ 0,009 en 15 m : à réussite proche, l'avant gagne toujours. En vrai, les passes vers l'avant réussissent 63 fois sur 100 (L12) et un avant-centre pressé garde le ballon 66,8 fois sur 100, un milieu défensif 76,5 (P5). C'est ce coût qui manque. Le repère « 30 à 37 % de passes en arrière » (L13) est de **faible fiabilité** : définition inconnue, latérales peut-être incluses. Il dit que 1,7 % est faux, pas où il faut arriver.
- **Centres.** `ValeurDuCentre` : p ≈ 0,30 à 0,35, valeur du second partenaire (≈ 0,05), soit ≈ 0,013 contre ≈ 0,03 à 0,04 pour la conduite le long de l'aile. Le centre **ne peut pas** gagner. Trois manques : un destinataire, une tête au but, des partenaires dans la surface.

### 1.4 Défaut 5 : les courses de 57 m

1. Le désigné qui n'est **ni couvert ni dernier** ne tacle pas (R102) ; il vise un point à 2 m du porteur, côté but, à l'allure 1 : 7 m/s contre 5,6. Il se tient à 2 m, hors de portée du tacle (1,5 m), **indéfiniment**. R155 n'arrête le porteur qu'à 0,5 m : jamais atteint.
2. De dos, Pdef = 0,50 − 0,15 + 0,035 = **0,385 < 0,50** : le poursuivant ne tacle jamais.
3. Un joueur à plus de 8 m n'est pas candidat (rayon de sortie). Le rang 3 de R160 (sans rayon) ne joue qu'à 24,5 m du but.
4. Seul le désigné peut tacler : un second défenseur à 1 m regarde.

Aucune règle n'interdit au central de monter : aucune source ne le dit, et le studio a écarté les rôles prédéfinis. C'est l'adversaire qui doit l'arrêter.

### 1.5 Défaut 8 : le favori et les fautes

- **Fautes (lu).** Le test du tacle compare Pdef, **attributs compris**, à 0,50. Lot différencié : central fort tacle 70 contre dribble 30, faible 40 contre 75. À l'arrêt, de face : fort 0,89, faible **0,44 : il ne tacle pas**. De dos : fort **0,59 : il tacle**, avec 0,25 de faute. D'où 24,2 fautes contre 6,6. En vrai, les faibles en font un peu plus (14,4 contre 12,4, table 05 §2).
- **Incertitude.** Aucune règle d'équilibrage n'est écrite : ce serait fabriquer un résultat. La supériorité passe en buts parce que chaque arrivée est convertie (1.2, 1.4). De plus, 75-80 contre 30-40 n'est pas « premier contre dernier » de façon établie : aucune source ne relie nos attributs au réel (À VALIDER C).

## 2. Comportements réels reproduits

| N° | Comportement réel | Source, fiabilité | Règle |
|---|---|---|---|
| J1 | Un joueur pressé perd souvent le ballon qu'il vient de recevoir ; l'avant-centre plus que le milieu. | P5 (CIES, 28 championnats) : **M** | R174 |
| J2 | On sert le joueur qui a de l'espace, on renverse vers l'ailier resté large. | Fiche 08, sujets 5, 7, 8 (A10, A11, A13, A15) : **M à F**, sans mesure | R175 |
| J3 | Un défenseur sur le chemin fait écran ; on ne gagne rien à conduire dans lui. | Fiche 08, sujet 5 ; fiche 05 (T2) : **M** | R176 |
| J4 | L'ailier centre tôt, au second poteau ou en retrait, vers des partenaires qui attaquent la surface. | Fiche 08, sujet 7 (A15 : 45 buts sur centre en Coupe du monde 2022 ; A17) : **F** | R177, R179 |
| J5 | Des buts viennent d'un centre repris ; le premier contact se dispute. | A15 ; fiche 05 (H1, H5) : **F** pour l'existence ; vitesse et précision d'une tête : **sans source** | R178 |
| J6 | Retarder : rester devant, freiner par petits pas, jusqu'à l'arrivée du soutien. | Fiche 04 (G2, G3) ; fiche 05 (T2) ; principe individuel 1 de Raphaël : **M** | R180 |
| J7 | Un partenaire battu : le défenseur le plus proche vient fermer. Un autre prend le relais quand le ballon entre dans sa zone. | G1, C2 ; fiche 08, sujet 1 (A2) : **M** | R181 |
| J8 | On engage selon le moment, la couverture et l'équilibre. | T1, T2, G3 : **M** ; aucun ne cite le niveau comparé des joueurs | R182 |
| J9 | Rater le ballon et toucher l'adversaire donne la faute ; les faibles en font un peu plus. | T1 : **f** ; PMC6856952 : **M** pour le sens | R183 |
| J10 | Le dernier défenseur « doit engager ». | T1 : **f** (une seule action analysée) | R184 |
| J11 | Une frappe juste après le contrôle est moins sûre qu'un ballon posé. | **Sans source** (question 2) | R185 |

## 3. Les règles

**Notations** : celles des specs 06 et 09. π : pression. Pas : 0,1 s. Π, Σ, Qadv, B, Qtir, Qcourse, S_k, V_k, w : inchangés. « Duel prévu » : DP1 à DP4. « Ligne » : `LigneDefensive`. « Dépassé » : R106.

### Le porteur

R174. **Recevoir n'est pas garder.** Allumée (sans effet sans R141 et DP). Partout où une valeur est lue pour un joueur J qui **reçoit** (passe au sol, lobée, chaque passe de S_k, N* de R144, remise du centre), au lieu L :
1. **Duel d'accueil** : le duel prévu, déroulé depuis Σ, J posé en L, vitesse nulle, tenant le ballon, geste « attendre ». D = le presseur que Π donne à ce lieu, à sa place de Σ, option « cadrer ». Départ au contrôle (t_D − `controle.delai` × 0,1). Aucun presseur : aucune perte.
2. **Deux chances de garder** : g0 = 1 − perte si le tacle prévu tombe dans les `controle.delai` premiers pas ; g1 = 1 − perte s'il tombe dans les `controle.delai` + `decision.periode` premiers pas (sinon 1). g1 ≤ g0.
3. **Valeur** : pour X et une chance g, net(X, g) = g × X − (1 − g) × Qadv(L). Alors
   - V_0 = max( net(Qtir ; g0) ; net(Qcourse ; g0) ; net(B(L) ; g1) ) ;
   - V_k = max( V_0 ; net(S_k ; g0) ).
   Tirer, jouer en une touche ou partir dans l'espace ne demandent que le contrôle ; **garder** demande de tenir face au défenseur.
4. Une valeur peut devenir négative : c'est voulu. Le porteur qui garde déjà le ballon ne lit pas R174 (R166 et R167 le font).
5. **Réductions exactes** : la borne de rang C2 (p × B − perte) n'est plus un minorant ; la remplacer par l'ordre de R32 ou par p × net(B ; g1). C1 (V ≤ 1) reste vraie. Test : mêmes notes avec et sans réductions.
- Éteinte : Q et V_k de R141 et R164. **Sans source** : J11-1 (un seul adversaire dispute la réception ; receveur à l'arrêt, tourné vers le but).

R175. **L'espace devant vaut le terrain gagné.** Allumée (sans effet sans R142) :
1. Qcourse = max( Qtir(X_s) ; B(X_s) ) si s ≥ 1, 0 sinon. Plus de retour à 0 au-delà de `tir.distance_max` : seul Qtir y est nul.
2. Si |v(L)| ≥ `centre.largeur_min`, une seconde course est lue le long de la touche, direction (1 ; 0), pas de 1 m, même test de liberté, jusqu'à 1 m de la ligne de but. Qcourse est la plus grande des deux. Le détail note `course_aile`.
3. Vaut pour tous les joueurs, receveur ou porteur, défenseur compris.
- Éteinte : R142. **Sans source** : J11-2 (la course vaut la carte de son point d'arrêt, sans décote pour le temps passé).

R176. **Conduire dans un corps coûte ce qui suit.** Allumée (sans effet sans R166 et DP). Quand la prévision d'une conduite finit par un arrêt R155 au pas j_b sans tacle avant : elle continue `decision.periode` pas, porteur arrêté, geste « attendre », mêmes DP2.1 à DP2.3, depuis E_{j_b}. Une perte trouvée là est celle de la conduite. Le lieu reste le point d'arrêt (PV-12).
- C'est la réponse au point 7 des écarts du LISEZMOI (« s'arrêter contre un corps ne lui coûte rien »). **À surveiller** : les arrêts sont prévus 2 à 4 fois trop souvent (PV-11), donc ce coût aussi ; compteur (d).
- Éteinte : DP2.4. **Sans source** : aucune de plus.

### Le centre

R177. **Le centre vise un partenaire.** Allumée (sans effet sans R146). La condition R146, 1 ne change pas.
1. **Candidats** : chaque partenaire J de champ, vu, en jeu (R37), dans la surface adverse (u ≥ L − 16,5 ; |v| ≤ 20,16) après sa course : Z_J = le point visé D de R38. L'option reste **une seule** (`centre`, deux tirages, même rang) : le meilleur candidat, au plus petit numéro à égalité. Aucun candidat : pas d'option centre.
2. **Réussite** p = p_vol × p_contact.
   - p_vol = bornerP(`passe.lobee_reussite_base` − `passe.lobee_perte_par_metre` × d − `passe.perte_pression` × π(P0) + technique) : R38 sans son terme de réception, remplacé par p_contact.
   - p_contact : A = les adversaires de champ qui, avec la réaction et la course de 2.2f, sont à `duel_aerien.rayon` de Z_J au temps du vol. A vide : 1. Sinon : la chance de R85 (`ChanceDuDuelAerien`) contre celui de A à la plus haute portée. Gardien : si la Physique lui donnerait ce ballon avant J, 0.
   - `ChanceDuDuelAerien` et `PorteeDeTete` passent dans `Match.Agents.Etat`, un seul exemplaire (comme DP3). La Physique ne change pas, au bit près.
3. **Valeur** Q = max( c_tete(J, Z_J) si R178 est allumée ; valeur de la remise de R146, 3 avec J1 = J ).
4. Note = p × Q − w × (1 − p) × Qadv(Z_J) + préférence `centre` × e, avec le w des passes. Le geste CENTRER porte `point_vise` = Z_J.
5. **Le centre est aussi une suite** : dans S_k (R164), si le lieu remplit R146, 1, le centre du joueur imaginé s'ajoute aux passes (sans préférence). C'est ce qui donne sa valeur à l'ailier servi (lève PV-3 pour le centre).
6. Le centre **en retrait** au sol est déjà une passe au sol vers un partenaire : rien à ajouter.
- Éteinte : R146. **Sans source** : J11-3 (réussite d'une lobée appliquée au centre).

R178. **La tête au but.** Allumée (Physique et `Etat` ; exige R133). **À coder seulement quand la question 1 a sa réponse.** Au contact d'une tête (R85, R109), hors zone de dégagement de R110 :
1. c_tete = la plus grande somme de `ChanceDuTir` sur les 9 largeurs × 3 hauteurs de R134, avec une seule vitesse `tete_but.vitesse`, départ à la hauteur h0 du contact (élévation vers viseH − h0 ; h(t) = h0 + vz × t, jamais sous 0), dispersion de R131 × `tete_but.facteur_dispersion`, E de R51 avec l'attribut `timing`. Contre, gardien, cadre : ceux du tir.
2. c_remise = la chance de tir (même fonction) du partenaire que R86 viserait, à sa place de la photo ; 0 s'il n'y en a pas.
3. Tête **au but** si c_tete > c_remise ; sinon R86. Ligne `tir` avec le champ `partie` = `tete`, après la ligne `duel` s'il y en a une ; l'issue suit R54 à R56 et R135. Deux tirages (z1, z2) du flux « physique » au lieu d'un.
- Éteinte : R86, R110, R111. **Sans source** : J11-4 (les deux valeurs), J11-5 (`timing` comme technique de tête).
- **Renvoi (2026-12-22)** : la Recherche n'a répondu qu'en partie (fiche 12). R206 (`15-lot-coups-de-pied-arretes-et-cartons.md`) propose deux valeurs provisoires (15 m/s ; 1) et la fait coder dans le lot 15 ; à valider par Raphaël.

R179. **Attaquer la surface.** Allumée (Décision, placement). Quand un partenaire tient le ballon et remplit R146, 1 (aile, dernier tiers) :
1. Trois points, repère de l'équipe, σ = le signe de v du ballon : premier poteau (L − 5,5 ; σ × 3,66), retrait (L − 11 ; 0), second poteau (L − 5,5 ; −σ × 3,66). Repères des Lois du jeu, pas des réglages. Chaque u est plafonné par R26 (limite − `placement.marge_hors_jeu`).
2. Dans cet ordre, chaque point prend, parmi les joueurs de champ restants, celui qui a la plus courte durée de course ; à égalité, le plus petit numéro. Exclus : le porteur, les membres de sa ligne défensive, un joueur sans décision.
3. Sa cible remplace R21 et R27 : ce point, allure 1, motif `appel_surface`. Relu à chaque pas, sans mémoire ; fini dès que la condition tombe.
4. Le joueur prévu n'est pas « l'avant-centre » : c'est le mieux placé.
- Éteinte : R27. **Sans source** : J11-6 (trois joueurs, ces trois points, la ligne qui reste). Point ouvert : À VALIDER A.

### La défense

R180. **Retarder, c'est ralentir le porteur.** Allumée (Décision, `GesteEtCibleDuDesigne`, donc lue aussi par le duel prévu). Pour le désigné D qui retarde (ni couvert ni dernier), **non dépassé**, à `approche.distance` ou moins du porteur, quand le porteur avance vers lui (sa vitesse projetée sur porteur → D > 0) : son allure est plafonnée à `placement.allure_base` (0,7). Il recule moins vite que le porteur lancé ; celui-ci vient sur lui, est arrêté par son corps (R155) ou doit dribbler, passer, contourner.
- S'il devient couvert, R102 est levée et R80 joue comme aujourd'hui. Dépassé : R103, R107 et R181.
- Éteinte : allure de R76, R98 et R124. **Sans source** : J11-7 (0,7 comme allure de recul).

R181. **Le suivant sort.** Allumée (Décision, cas nouveau « g », après (f)). Équipe E sans ballon, porteur adverse P de champ, ballon `tenu`, en jeu :
1. **Porteur que personne ne tient** : aucun désigné, ou désigné dépassé. Désigner, parmi les joueurs qui peuvent l'être et ne sont **pas dépassés**, celui au plus petit k de la mesure de R115 (point de cadrage), **sans rayon de sortie**. Hors ligne d'abord ; un membre de la ligne seulement si aucun autre n'a de mesure, et s'il respecte R123. R119 ne lui est pas appliquée : il sort pour retarder. Option `cadrage`. Personne : rien ne change (la ligne recule, R151).
2. **Relais au contact** : si un joueur J de E, non dépassé, est à `tacle.distance` ou moins de P alors que D est plus loin ou dépassé, J devient le désigné à ce pas.
3. Le choix est refait à chaque pas tant que la condition est vraie ; un désigné choisi par 1 et non dépassé est gardé (pas de va-et-vient). R160 garde sa zone.
- Éteinte : R115, R160. **Sans source** : J11-8 (aucune limite de distance ; hors ligne d'abord).

R182. **On tacle sur la situation.** Allumée (Décision, R80). Le test devient : P_sit ≥ `tacle.seuil` − A × `tacle.part_agressivite`, avec P_sit = la formule de R83 **sans** le terme des attributs (base, angle, vitesse, bornes). L'issue du duel garde Pdef, attributs compris.
- **Test exact** : `tacle` = `dribble` pour les deux joueurs : même décision qu'éteinte, au bit près.
- Éteinte : R80. **Sans source** : J11-9 (un défenseur ne se juge jamais inférieur).

R183. **La faute est à celui qui est en retard.** Allumée (Physique, R82 et R172 ; et le duel prévu). Pfaute = borner( (`faute.base` + `faute.part_dos` × [a = −1] + `faute.part_agressivite` × A) × ρ ; `faute.min` ; `faute.max` ), ρ = (1 − Pdef) / (1 − P_sit). Attributs égaux : ρ = 1, rien ne change. Dominé : plus de fautes. Dominant : moins. P_sit = 1 : ρ = 1. R173 ne change pas.
- Éteinte : R82, R172. **Sans source** : J11-10 (la forme de ρ).

R184. **Le dernier doit engager.** Allumée (Décision, R80). Si le désigné est **dernier** (R102, (b) : aucun partenaire de champ non éliminé plus près de son but que le porteur) et à `tacle.distance` ou moins, il tacle sans condition de seuil. Délais et élimination de R84 inchangés. Un poursuivant dont toute l'équipe est dépassée entre dans ce cas.
- Éteinte : seuil de R80 (ou de R182). **Sans source** : aucune de plus que « dernier » (point 81 de la spec 01).

R185. **La première touche n'est pas un ballon posé** (réservée). **À coder seulement quand la question 2 a sa réponse.** Pour un tir, dans la chance comme dans la Physique : E est multiplié par 1 + `tir.part_premiere_touche` × max(0 ; 1 − τ / `tir.duree_reglage`), τ = temps depuis que le tireur a obtenu le ballon. Tir imaginé (Qtir d'un receveur) : τ = `controle.delai` × 0,1 ; au bout d'une course : ce temps plus la course. `tir.part_premiere_touche` = 0 : au bit près de l'état éteint.

**Hasard** : R174 à R177 et R179 à R184 n'ajoutent aucun tirage. **Miroir** : tout est écrit dans le repère de l'équipe.

## 4. Données

| Nom dans `agents.json` | Valeur | Unité | État |
|---|---|---|---|
| `tete_but.vitesse` | **aucune avant la question 1** | m/s, > 0 | R178 non codée |
| `tete_but.facteur_dispersion` | **aucune avant la question 1** | facteur, ≥ 1 | R178 non codée |
| `tir.part_premiere_touche` | **aucune avant la question 2** | part, ≥ 0 | R185 non codée |
| `tir.duree_reglage` | **aucune avant la question 2** | s, > 0 | R185 non codée |

Les dix autres règles n'ont **aucune valeur nouvelle**. Tout est caché au joueur.

| Règle | Propriété | Clé `regles_allumees` | Exige (sinon sans effet) |
|---|---|---|---|
| R174 | `AvecReceptionDisputee` | `reception_disputee` | R141, DP |
| R175 | `AvecEspaceQuiVaut` | `espace_qui_vaut` | R142 |
| R176 | `AvecSuiteDuChoc` | `suite_du_choc` | R166, DP |
| R177 | `AvecCentreVersUnPartenaire` | `centre_vers_un_partenaire` | R146 |
| R178 | `AvecTeteAuBut` | `tete_au_but` | R133 |
| R179 | `AvecAppelsDansLaSurface` | `appels_dans_la_surface` | — |
| R180 | `AvecRetardQuiRalentit` | `retard_qui_ralentit` | R102 |
| R181 | `AvecSuivantQuiSort` | `suivant_qui_sort` | R115 |
| R182 | `AvecTacleSurLaSituation` | `tacle_sur_la_situation` | R80 |
| R183 | `AvecFauteDuRetard` | `faute_du_retard` | R82 |
| R184 | `AvecDernierQuiEngage` | `dernier_qui_engage` | R102 |
| R185 | `AvecPremiereTouche` | `premiere_touche` | R133 |

**Option** `--avec-jeu-ouvert` : R174 à R177, R179 à R184 (puis R178 et R185 une fois sourcées). Refusée sans les options des chantiers 1 à 5, des corrections et de la valeur de la possession, avec la commande entière dans le message. `match`, `rejouer` et `lot --differencie` l'acceptent ; un test le vérifie. Le programme `mesure_valeur_de_la_possession` accepte chaque règle séparément, R164 comprise.

## 5. Compteurs et auto-évaluation

**Compteurs hors journal**, bloc « Jeu ouvert (R174 à R185) » :
- (a) Par joueur : ballons reçus, passes, tirs ; part des passes réussies entre les deux mêmes joueurs ; part du temps du ballon par couloir (cinq de 13,6 m).
- (b) **La suite tient-elle ?** Options choisies par la suite (R164) : part où le receveur joue la passe ou le centre prévu à sa première décision ; ballon gardé prévu contre constaté.
- (c) **Le duel d'accueil** : gardes prévues (g1) et constatées, par tranche, comme le compteur (c) de la spec 09. Repère : P5.
- (d) Chocs R155 prévus et constatés ; pertes dans les `decision.periode` pas suivants, prévues et constatées.
- (e) Centres évalués, choisis, premier contact gagné, têtes au but ; joueurs dans la surface au centre.
- (f) Conduites de plus de 15 m et de plus de 30 m ; désignations par R181 (cas 1, cas 2) ; tacles par angle et par équipe ; fautes par équipe.
- (g) Durée d'un match, avant et après.

**Auto-évaluation, après coup, jamais réglée** (table 05, par équipe et par match ; « audit » : base / forte / faible) :

| Mesure | Réel | Audit | Si l'écart reste, chercher dans |
|---|---|---|---|
| L1 tirs | 11,5 à 14 | 44 / 65 / 10 | (f), (b) |
| L2 part cadrée | 35 à 41 % | 59 à 71 % | R185, contre |
| L3 buts | 1,2 à 1,5 | 11 / 30 / 2 | défense, gardien |
| L5 tirs dans la surface | 62 à 68 % | 35 / 76 à 88 % | (b) |
| L30 possessions finissant en tir | 8,8 à 9,8 % | 25 % | (c) |
| L8 passes par possession | 2,8 à 5,1 | 1,9 / 2,4 / 1,1 | (c), (b) |
| L10 passes tentées | 425 à 475 | 299 / 553 / 299 | L8 |
| L11 réussite des passes | 77 à 86 % | 78 à 86 % | à ne pas casser |
| L12 vers l'avant ; L13 vers l'arrière (**f**) | ~34 % ; 30 à 37 % | 82 % ; 1,7 % (base) | (b), J11-1 |
| L17 centres en jeu ouvert | 9,5 à 12 | ~2 | (e), R178 |
| L18 dribbles | 15 à 19,5 ; 45 à 52 % | 13 ; 40 % | R180 |
| L19 tacles | 15 à 17,7 ; ~60 % | 23 ; 56 % | R181, R184 |
| L20 fautes | 10,7 à 13 ; faibles + 2 | 6,6 / 24,2 / 6,6 | R182, R183 |
| Fort contre faible (§2) | tirs × 1,4 ; passes × 1,4 | × 6 ; × 1,85 | À VALIDER C |

Sans repère, donc regardés sans verdict : passes latérales, entrées dans la surface, tirs contrés, part des tirs par joueur, conduites longues, part des tirs à la première touche. Possession : relever les **deux** définitions (lot, trames).

## 6. Validation : situations S122 à S131

Repère : A attaque vers u = 105, positions (u ; v). Attributs 50 (7 m/s ; 4 m/s² ; conduite 5,6 m/s), crans 3, gardien B en (103 ; 0). Joueurs non cités hors de vue et à plus de 15 m. Toutes les règles des lots précédents et du lot allumées, sauf R178, R185 et mention contraire. Chaque scène a sa variante `sans-regle`. **Si une scène ne montre pas ce qu'elle annonce, on change ses positions, jamais le constat ni une valeur.** Les notes « à la main » prennent le lieu à la place du receveur (W se lit dans le programme) et ne comptent pas Qtir.

**S122 « l'attaquant marqué ou le milieu libre » (R174 ; R164 et R175 éteintes).** A4 porteur en (55 ; 0), libre. A10 en (83 ; 0), B4 en (84,4 ; 0), B5 en (89 ; 4) qui le couvre (7,2 m). A8 en (68 ; −14), libre.
- Passe vers A10 : p = 0,95 − 0,168 − 0,130 = 0,652. Vers A8 : p = 0,835.
- `sans-regle` : A10 : 0,652 × 0,0400 − 0,348 × 0,0067 = **0,0238** ; A8 : 0,835 × 0,0260 − 0,165 × 0,0104 = **0,0200**. Il sert l'attaquant marqué.
- Allumée : duel d'accueil de face, à l'arrêt : Pdef 0,65, perte 0,585, g1 = 0,415. Garder vaut 0,415 × 0,0400 − 0,585 × 0,0067 = 0,0127. Note vers A10 : **0,0060** ; vers A8 : 0,0200. **Il sert le milieu libre.**
- A10 resterait choisi si tirer ou partir valait net plus de 0,0342 : le lire dans les notes ; si c'est le cas, l'éloigner.
- `demarque` : B4 et B5 retirés : A10 est servi. La règle n'interdit pas l'attaquant.

**S123 « l'ailier a de l'espace » (R175 ; l'autre bouge dans la prévision).** A8 porteur en (60 ; 0). A6 en (72 ; 24), libre. B2 en (78 ; 10).
- Vol estimé 26,8 / 13 + 0,2 = 2,26 s. Le long de la touche : au point (78 ; 24), A6 arrive à 3,33 s, B2 à 3,43 s (libre) ; au point (79 ; 24), 3,51 s contre 3,44 s (pris). **s = 6**, à 36,1 m du but. Vers le but : à 4 m, 2,97 s contre 3,14 s (libre) ; à 5 m, 3,15 s contre 3,03 s (pris). **s = 4**, à 36,8 m du but.
- `sans-regle` : la course vers le but finit à plus de 35 m, donc vaut 0 : B(40,8 m) = **0,0252**. Allumée : course vers le but 0,0280, le long de la touche 0,0285 : Q = **0,0285**, détail `course_aile`.
- `ferme` : B2 en (75 ; 24) : s petit ou nul, la valeur retombe.

**S124 « conduire dans un défenseur » (R176).** A7 porteur lancé vers un corps B8 non désigné, posté sur son chemin ; B6 désigné, couvert, arrive à 1,5 m de face juste après l'arrêt.
- `sans-regle` : aucune perte prévue, p = 1. Allumée : B6 arrivé, à l'arrêt : perte 0,585, **p = 0,415**. Positions exactes fixées par le développeur pour que l'arrêt précède le tacle ; test « prévision = journal » (DP5).

**S125 « le centre vise quelqu'un » (R177 ; test de la note).** A7 en (94 ; 26), libre. A9 en (96 ; 2), B4 au contact, attributs et tailles égaux.
- d = 24,1 m ; p_vol = 0,80 − 0,120 = 0,680 ; p_contact = 0,50 ; **p = 0,340** ; `point_vise` = (96 ; 2).
- `seul` (B4 retiré) : p = 0,680. `personne` (aucun partenaire dans la surface) : **pas d'option centre**.
- `avec-tete` (R178, c_tete imposée à 0,12) : 0,340 × 0,12 − 0,660 × 0,0051 = **0,0374**, contre au mieux 0,0359 pour la conduite le long de l'aile (B à 26,7 m) : le centre peut gagner. `sans-tete` : la remise seule ; on note l'écart. **Tant que R178 n'est pas codée, le centre restera rare : c'est attendu.**

**S126 « la tête au but » (R178, après la question 1).** Ballon en vol vers A9 en (96 ; 1), seul, aucun partenaire à 15 m : ligne `tir`, `partie` = `tete`. `loin` : A9 en (80 ; 0), A10 libre en (88 ; 4) : remise. `sa-surface` : un défenseur dégage (R111), inchangé.

**S127 « attaquer la surface » (R179).** A6 porteur en (92 ; 28). A10 en (90 ; 6), A11 en (90 ; −6), A7 en (82 ; 8), B avec sa ligne à 97. **Ce qu'on voit** : trois joueurs courent, un par point, motif `appel_surface` ; aucun membre de la ligne de A n'y va ; aucun n'est au-delà de u = 96. `au-centre` : ballon en (92 ; 10) : aucun appel.

**S128 « retarder, c'est ralentir » (R180 ; l'autre bouge).** A4 lancé à 5,6 m/s en (50 ; 0). B8 désigné, 2 m devant, déjà en recul, ni couvert ni dernier.
- `sans-regle` : B8 garde 2 m : le porteur avance sans être gêné.
- Allumée : B8 recule à 4,9 m/s au plus ; l'écart se ferme de 0,7 m/s : de 2 m à 0,5 m en 2,1 s, soit **environ 12 m** de course, puis arrêt R155 ou autre choix du porteur.
- `couvert` : un partenaire à 6 m derrière B8 : à 1,5 m (0,7 s, 4 m), Pdef = 0,50 + 0,15 − 0,0175 = **0,6325** : TACLER.

**S129 « le suivant sort » (R181).** A4 lancé en (40 ; 0), B9 dépassé en (38,5 ; 1), B8 en (52 ; 6), à 13,4 m ; ligne de B à u = 70. `sans-regle` : personne devant lui. Allumée : B8 désigné au premier pas, option `cadrage` ; la ligne ne sort pas. `contact` : B7 non désigné à 1,2 m devant le porteur, désigné à 3 m : B7 prend le relais au pas même.

**S130 « le faible tacle, le fort attend » (R182, R183, R184).** Porteur à l'arrêt, défenseur à 1,4 m, couvert.
| Cas | Pdef | P_sit | Éteint | Allumé | Pfaute éteinte → allumée |
|---|---|---|---|---|---|
| Faible (40 contre 75), de face | 0,44 | 0,65 | ne tacle pas | **tacle** | 0,10 → **0,160** |
| Fort (70 contre 30), de face | 0,89 | 0,65 | tacle | tacle | 0,10 → **0,031** |
| Fort, de dos | 0,59 | 0,35 | tacle | **attend** | — |
| Égaux, de face | 0,65 | 0,65 | tacle | tacle | 0,10 → 0,10 |
- `dernier` (R184) : A9 lancé à 5,6 m/s, B4 juste derrière à 7 m/s, à 1,4 m, tous les B dépassés : Pdef = 0,385. `sans-regle` : aucun geste. Allumée : TACLER, faute 0,25, perte 0,385 × 0,75 = **0,289**.

**S131 « les scènes d'avant tiennent »** : S88, S90, S110, S112, S115 et S117 rejouées avec le lot. Un constat perdu est expliqué par ablation et relu avec `design-tactique` avant tout code de plus.

**Tests de sens** :
1. Tout éteint : les empreintes du LISEZMOI du jour, au bit près (au 21/12 : graine 42 `6adb.4c65.52ef`, graine 18 `6902.564c.223a` ; avec les lots précédents, les leurs). S01 à S121 inchangées. Aucun test affaibli.
2. Chaque interrupteur seul ne change que ce qu'il nomme.
3. R182 et R183 seules, sur `base` (tous à 50) : **empreinte identique** à éteintes.
4. R174 : approcher un adversaire du receveur ne fait jamais monter sa valeur ; g1 ≤ g0 ≤ 1 ; sans presseur, valeur de R141.
5. R175 : Qcourse allumée ≥ Qcourse éteinte ; ajouter un adversaire ne la fait jamais monter.
6. R177 : p_contact = la chance que la Physique joue, au bit près. R180, R182, R183, R184 : prévision = journal (DP5).
7. R181 : jamais un dépassé, jamais un éliminé, jamais deux désignés.
8. Miroir des deux équipes ; deux photos identiques, même match ; réductions exactes prouvées par l'empreinte.

## 7. Ordre de travail et critères de fin

1. **Recherche**, en parallèle : questions 1 et 2 (bloquent R178 et R185 seulement).
2. **Code** : défense (R180 à R184, R183 avec `tech-moteur-physique`) ; porteur (R174 à R176) ; centre (R179, R177) ; puis R178 et R185.
3. **Mesure cumulée**, `differencie` 20 graines et `base` 10 graines : J0 = configuration de l'audit (sans R164) ; J1 = + R180 à R184 ; J2 = + R174 à R176 ; J3 = + R177, R179 ; J4 = + R164 ; J5 = + R178, R185. Puis J4 sans chacune des règles. À chaque étape : compteurs, tableau de la section 5, durée. La défense passe d'abord pour que les règles du porteur prévoient la défense qui va jouer.
4. Textes à récrire dans la même tâche : en-têtes de `ValeurDuJeu.cs`, `ValeurDeLaPossession.cs` (C2, « centre inchangé »), `TaclerEtDribbler.cs` (R80), `DuelsAuSol.cs` (R82), `JeuDeTete.cs` ; LISEZMOI.

**Fini quand** :
- tests 1 à 8 verts, `cd jeu && ./simu verifier` en entier ;
- S122 à S131 montrent leurs constats aux nombres écrits (S126 : après la question 1) ;
- J0 à J4 sont dans le LISEZMOI, avec l'intervalle à 95 % des parts ;
- le contrôleur de réalisme relit deux matchs au journal et répond par oui ou non : un milieu et un ailier reçoivent-ils dans des positions libres ? un porteur fermé ressort-il ? un porteur lancé est-il arrêté ou obligé de choisir ? un ailier centre-t-il quand la surface est occupée ?
- chaque couloir de la table encore dépassé a **une cause nommée** (règle, point sans source ou défaut hors lot). Un écart ne se règle jamais par une valeur : il ouvre un diagnostic, puis une règle sourcée.

## 8. Ce que le joueur voit

Rien de nouveau dans l'éditeur, aucune vérité affichée. `centre`, `tir`, `conduite`, `risque_passe`, `agressivite_duel` et `bloc.agressivite_tacles` gardent leur place. `entree_surface` et `dernier_tiers.centres` restent non lus (étape 4) : aucun réglage n'est promis. En visionneuse : attaquants servis quand ils sont démarqués, relais par les milieux, ailiers lancés dans l'espace, trois joueurs qui attaquent la surface, un défenseur qui se met en travers d'un porteur lancé.

**Clubs adverses** : mêmes règles, même photo. Aucune équipe ne connaît l'agressivité d'en face (PV-5).

## 9. Trois exemples

1. **Cas courant (S122)** : l'attaquant marqué passe de 0,0238 à 0,0060, le milieu libre reste à 0,0200 : le milieu est servi.
2. **Cas limite (S128)** : le porteur lancé à 5,6 m/s rattrape en 12 m le défenseur qui recule à 4,9 m/s. Contre un défenseur de vitesse 100 (9 m/s, donc 6,3 m/s en recul), il ne le rattrape pas : le défenseur rapide peut l'accompagner jusqu'à l'arrivée du soutien.
3. **Le joueur se trompe** : il met `agressivite_duel` et `agressivite_tacles` au cran 5 dans son équipe faible (A = 1). Seuil 0,30 : ses défenseurs taclent aussi de dos (P_sit 0,35), avec une faute de base 0,33 multipliée par (1 − 0,14) / (1 − 0,35) = 1,32, soit 0,44. Il croyait récupérer des ballons, il donne des coups francs.

## 10. Cas limites

- Aucun presseur, ou presseur éliminé : g0 = g1 = 1. Receveur gardien : pas de duel d'accueil (R80 ne le tacle pas).
- Course le long de la touche quand le lieu est à moins de 2 m de la ligne de but : aucune.
- Conduite dont le tacle est prévu avant le choc : R176 sans effet.
- Centre : partenaire hors-jeu exclu ; Z_J hors du terrain : écarté.
- R179 : moins de trois joueurs disponibles : les premiers points seulement. Deux points confondus par le hors-jeu : on garde les deux v.
- R181 : tous dépassés : personne à désigner devant ; le désigné en place reste et R184 joue.
- R182, R183 : positions confondues : a = 0.

## 11. Hors périmètre

Penalty, corner, coup franc, hors-jeu, cartons (défauts 6, 7). Duels aériens et passes coupées (9). Fatigue, forme du jour (10). Le gardien face au porteur à 1 m : il ne peut pas prendre le ballon dans les pieds (`TacleSelonR80` l'exclut), l'audit le montre, mais aucune source lue ne dit quand il plonge : question 4, puis règle. Conduite vers l'arrière ou le côté : aucune source. Taille du corps qui contre un tir (0,5 m).

## 12. Points sans source et questions pour la Recherche

J11-1 à J11-10 : dits à chaque règle. Lire d'abord `recherche/index-recherches-web.md`.
1. **(bloque R178)** Vitesse du ballon et précision d'une tête au but ; buts et cadrés des tirs de la tête ; réussite d'un centre selon les attaquants présents.
2. **(bloque R185)** Précision d'un tir en une touche ou juste après contrôle, contre ballon posé ; part des tirs et des buts en une touche.
3. Vitesse de recul d'un défenseur face à un porteur (J11-7).
4. Quand le gardien plonge dans les pieds d'un attaquant seul ; réussite.
5. Ballon gardé par un receveur marqué dos au but (J11-1).
6. Joueurs dans la surface au moment d'un centre (J11-6).
7. Part des tirs par poste ; longueur des conduites par poste ; passes avant, latérales, arrière avec une définition écrite (calculable sur Wyscout, CC BY 4.0).
8. Part des matchs gagnés par le premier contre le dernier ; écart de réussite aux duels entre eux.

## À VALIDER PAR RAPHAËL

A. **R179 prend le pas sur tes photos** : quand un partenaire a le ballon sur l'aile près du but, trois joueurs quittent leur place pour la surface. *Proposition* : oui, et `entree_surface` réglera qui y va à l'étape 4.
B. **Un central libre peut encore monter balle au pied** : c'est l'adversaire qui l'arrête, pas une interdiction. *Proposition* : garder.
C. **Le lot « forte contre faible » est peut-être plus déséquilibré que premier contre dernier.** *Proposition* : ajouter un lot intermédiaire (`design-equilibrage`) et ne juger « x 1,4 » que sur un écart justifié ; ne jamais aider le faible par une règle.
D. **R164 est gardée et jugée sur sa prévision**, pas sur les buts. *Proposition* : garder.
E. **La tête au but et la première touche attendent la Recherche**, comme ta règle le demande. Conséquence : à J4, les centres resteront rares et la part de tirs cadrés trop haute.
