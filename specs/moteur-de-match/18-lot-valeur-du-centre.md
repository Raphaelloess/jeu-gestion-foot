# Lot 18 « valeur du centre » : le centreur juge ses chances d'être servi et ce que fera l'attaquant (R219)

SOURCE : `qualite/balayage/2026-12-23/carte-des-causes.md` (« Décision de centrer », « Pourquoi le centre n'est jamais choisi », « Centres : résultat réel ») et `centres.csv` ; `recherche/tactique/14-decision-de-centrer.md`, `recherche/tactique/12-tete-tir-de-premiere-gardien-coups-de-pied-arretes.md`, `recherche/statistiques/06-jeu-par-les-cotes.md` ; chapitres 6 (« Balle au pied », « Dernier tiers ») et 7 (options du porteur) du doc. Code lu : `LeCentreVersUnPartenaire.cs`, `JeuDeTete.cs`, et en partie `LeBallonJoue.cs`, `CourseAuBallon.cs`, `ValeurDuJeu.cs`, `ValeurDeLaPossession.cs`, `LePorteurDecide.cs`, `Lot15.cs` (Décision et Physique), `ModeleDuTir.cs`, `ModeleDuTirLot15.cs`, `Interrupteurs.cs`. Règles voisines : R53, R57, R58, R70, R85, R109 (spec 01), R133 (spec 05), R140, R141, R144, R146 (spec 06), R164, R168 (spec 09), R170 (chantier 5), R174, R177 à R179, R185 (spec 11), R206 (spec 15), R218 (spec 17).

CE QUE LE JOUEUR CHERCHE À FAIRE : amener le ballon sur l'aile et trouver un attaquant dans la surface, qui reprend le centre au but.

Écrit le 2026-12-24 par `design-tactique`, repris le même jour : la croyance de réussite et la valeur du centre sont traitées ensemble. Spécification seulement : rien n'est codé ni mesuré. **Aucun chiffre n'est visé**, ni un nombre de centres, ni une part de centres réussis. Les exemples sont calculés à la main ; le code fait foi au dernier chiffre.

## En bref, pour Raphaël

| Ce qu'on a vu | R219 | En une phrase |
|---|---|---|
| Le centreur se croit servi 56 à 68 fois sur 100 ; dans le match, 30 centres sur 100 arrivent | **Partie A, la réussite** | Il suit le ballon des yeux : où il peut tomber, qui peut le couper avant, qui est à l'arrivée. |
| L'ailier bien placé ne centre presque jamais (1 fois sur 31) | **Partie B, la valeur** | Un centre réussi vaut ce que l'attaquant peut en faire : tête au but, ou contrôle puis tir. |

**Un seul interrupteur pour les deux parties**, éteint par défaut : on ne peut pas allumer l'une sans l'autre. **Aucune valeur nouvelle.**

**À savoir avant de commencer** :

- la partie A ne baisse pas toujours la croyance. Elle la baisse quand un défenseur est sur le chemin du ballon ; elle la monte quand l'attaquant est vraiment seul ;
- la partie B seule serait dangereuse : dans l'exemple de la section 3, elle ferait choisir un centre qu'un défenseur coupe trois fois sur quatre ;
- l'option « centre » reste rare tant que le porteur est rarement sur l'aile. R219 n'y change rien.

## 1. Diagnostic

### 1.1 Ce qui est mesuré

- **La croyance** (graine 1, un match) : centre offert 31 fois, choisi 1 fois ; note de 0,005 à 0,025, réussite p de 0,56 à 0,68, valeur q de 0,03 à 0,04 ; la meilleure option le dépasse de 0,094 en médiane (attente du démarquage : 0,12 à 0,30).
- **Le résultat** (6 graines) : 1,42 centre par équipe et par match ; 0,42 reçu (30 %), 0,75 contré (53 %), 0,25 autre (18 %).

**Prudence.** 1,42 par équipe et par match, cela fait **17 centres en tout** (5 reçus, 9 contrés, 3 autres). La vraie part de centres reçus peut être n'importe où entre 13 et 53 % environ. De plus, la croyance porte sur les centres **offerts** d'une graine, le résultat sur les centres **joués** de six. Le sens de l'écart est crédible, sa taille ne l'est pas encore : c'est le compteur (e) qui le dira, centre par centre.

### 1.2 D'où vient la croyance trop haute

p = p_vol × p_contact (R177, 2).

1. **p_vol** (0,80 − 0,005 × distance − pression) est la réussite d'une passe lobée, reprise pour le centre sans source (J11-3). Il ne regarde aucun défenseur.
2. **p_contact** ne regarde qu'**un point et un instant** : qui peut être à 1,5 m du point visé quand le ballon y retombe. Une croyance de 0,56 à 0,68 dit que, presque toujours, personne n'y est.
3. **Le moteur, lui, suit tout le vol.** Quatre faits que le centreur ignore :

| Ce que fait la Physique | Ordre de grandeur, centre de 24 m |
|---|---|
| Le ballon redescend à hauteur de tête bien avant le point visé : un défenseur placé là le coupe (R109) | Les 5 derniers mètres pour un joueur qui touche à 2,10 m ; 7 m à 2,60 m |
| Le ballon part du pied : un défenseur dans les jambes du centreur le touche (R58) | Les 2 premiers mètres |
| Le gardien prend tout ce qui passe à 1,2 m de lui, sous 2,44 m (R70) | Sur tout le trajet, pas seulement au point visé |
| Le ballon ne tombe pas où il est visé (R53) | Écart type : 1,3 m sur le côté, 1,9 m en longueur |

### 1.3 D'où vient la valeur trop basse

1. La valeur d'un centre réussi est celle de la place de J2, le partenaire le plus proche du receveur J1 (`ValeurDeLaRemise`). Ce que J1 peut faire du ballon n'est lu nulle part.
2. **La Physique fait déjà la tête au but** (R206, allumée dans la candidate) : le porteur ignore un effet que le moteur exécute.
3. Quand personne ne dispute le ballon, il n'y a en général pas de tête : J1 contrôle du pied. La remise de la tête, que le centreur imagine, n'a alors pas lieu.
4. Une passe compte le tir de son receveur et la passe suivante (R164) ; le centre ne compte ni l'un ni l'autre. L'unité est pourtant la même : une probabilité de but.

Le seuil d'aile (20 m de l'axe) est conforme à la source : on n'y touche pas.

## 2. Comportements réels reproduits, et leurs sources

Fiabilité : **F** forte, **M** moyenne, **f** faible.

| N° | Comportement réel | Source, fiabilité | Place dans R219 |
|---|---|---|---|
| C1 | Celui qui reçoit un centre finit souvent lui-même : 59,7 % des centres complétés mènent à un tir direct. | Fiche 14, fait 7 (FIFA, Coupe du monde 2022) : **M**, « centre complété » non défini | Partie B entière |
| C2 | Un corner centré donne un tir au premier contact dans 20,8 % des cas. | Fiche 12, C2 (Premier League 2022-23) : **M** | Partie B, tête, corners compris |
| C3 | La tête au but se prend presque toujours au centre de la surface, et cadre à peu près autant que le pied. | Fiche 12, T1, T2 : **f à M** | Partie B, tête |
| C4 | Environ 73 % des buts viennent du « premier contact ». | Fiche 12, F1 (Espagne 2019-20) : **M** pour la part, **f** pour la définition, qui n'est pas écrite | Partie B, le sens seulement |
| C5 | On centre davantage quand les attaquants sont nombreux par rapport aux défenseurs dans la surface, et quand on a de l'espace. | Fiche 14, fait 2 (un club, 30 matchs) : **f à M** | Partie A : attaquants et défenseurs dans la surface |
| C6 | Le centre donne plus souvent un tir quand le défenseur est loin du centreur et que les receveurs sont près du but et groupés. | Fiche 14, fait 4 (même étude) : **f à M** | Partie A : départ du ballon, autres attaquants |
| C7 | La réussite est plus haute depuis les zones larges loin de la surface, « moins de monde ». | Fiche 14, fait 11 (cinq championnats, avant 2014) : **M** | Partie A : c'est le monde qui compte ; la distance **seule** n'est pas sourcée |
| C8 | Un centre rapporte peu : 23,6 % à 28,9 % arrivent, environ 2 % donnent un but dans les 6 s. | 23,6 % : fiche 14, fait 11 et fiche 12, T4. 28,9 % : fiche 14, fait 7. But : fiche 06, fait 6. **M** | Repère de contrôle, **jamais une cible** |

**Rectification** : la carte des causes attribue les « 24 à 29 % » à la fiche 06. Ils n'y sont pas ; ils viennent des fiches 12 et 14.

**Ce qui a une source et ce qui n'en a pas** :

| Élément | Source ? |
|---|---|
| Défenseurs et attaquants dans la surface | **Oui, le sens** (C5, C7). Aucune ampleur |
| Défenseur proche du centreur | **Oui, le sens** (C6) |
| Le receveur finit lui-même (partie B) | **Oui** (C1 à C4) |
| Fermeture de la trajectoire | **Non** : c'est ce que fait le moteur (L18-6) |
| Distance de la zone visée, dispersion du centre | **Non** (L18-7, J11-3) |
| Le centreur prévoit bien les courses et les chutes | **Non** (L18-8, L18-9) |
| Il connaît parfaitement son attaquant | **Non** : choix révisable (L18-3) |

## 3. La règle

**Notations.** Celles de la spec 11. J = J1, le partenaire visé ; Z_J, le point visé ; d, la longueur du centre ; J2, le partenaire de champ le plus proche de J (R146, 3) ; B, la carte de fond ; Π, la défense projetée (R141) ; Q_remise, la valeur de R146, 3 telle qu'elle est aujourd'hui.

R219. **Le centreur juge son centre sur ce que fera le ballon, puis sur ce que fera celui qui le reçoit.** Allumée (exige R141, R177 et R206), elle remplace p et Q du centre **ensemble**.

### Partie A : la réussite

Même principe que R133 pour le tir : **le centreur fait la somme sur les vols possibles, la Physique en tire un seul.**

A1. **Les vols.** La grille de R133 (14 × 14 nœuds, mêmes poids). Pour chaque nœud (z1 ; z2), le vol exact de R53 : direction tournée de z1 × `passe.erreur_angle` × `passe.lobee_facteur_erreur` × E, longueur d × (1 + z2 × `passe.lobee_erreur_distance` × E), à `passe.lobee_vitesse`. E est celui de R51 : pression, course et technique du centreur y sont déjà.

A2. **Où peut être un joueur à l'instant τ.** Il continue sa course du moment (place + vitesse × τ), puis corrige après son temps de réaction, avec la course de R57. Il **couvre** un point s'il peut y être, au rayon de contact près. Sa distance totale ne dépasse jamais vitesse maximale × τ. Même calcul pour les deux équipes.

A3. **Le premier contact.** Le long de chaque vol, pas par pas, le premier de ces faits termine le vol :

| Fait | Conditions (celles de la Physique) | Le ballon est à |
|---|---|---|
| Pied | Hauteur ≤ `ballon.hauteur_pied` ; rayon `controle.rayon`, ou `controle.rayon_surpris` avant la fin de la réaction (R58) | Celui qui le touche |
| Tête disputée | Descente, ballon à hauteur de tête (R170) ; un joueur de chaque équipe couvre le point à `duel_aerien.rayon` | Partagé selon la chance de R85 |
| Tête seule | Même hauteur ; **ballon disputé** au sens de R57 (chaque équipe y envoie quelqu'un) et ce joueur est l'envoyé (R109) | L'envoyé |
| Gardien adverse | Hauteur ≤ 2,44 m, à `gardien_provisoire.portee` (R70) | L'adversaire |
| Sortie du terrain, ou partenaire hors-jeu qui touche le premier | R63, R62 | Perdu |
| Rien avant la chute | — | L'équipe du joueur qui atteint le premier le point de chute |

A4. **Les parts.** En sommant les poids : p_tête et p_pied (J le premier, de la tête ou du pied), p_autre (un autre partenaire), et p_perdu = 1 − p_tête − p_pied − p_autre. **p = p_tête + p_pied + p_autre** : c'est exactement ce que le journal compte « reçu ».

A5. **p_vol et p_contact ne sont plus lus** pour un centre. Pas de plancher ni de plafond : un centre certain d'être coupé vaut 0.

**Interdit** : corriger p par un facteur pour retrouver 30 %, 24 % ou 29 %. Si p est encore faux, on cherche quel fait de A3 manque.

Les quatre éléments demandés sont donc tous lus sans aucun coefficient : la **distance** (vol plus long : plus d'écart, plus de temps pour les défenseurs), la **fermeture** (contacts en route), les **défenseurs près de la cible** (duel), la **présence d'attaquants** (p_autre ; sans aucun candidat, pas d'option centre, R177).

### Partie B : la valeur

B1. **J de la tête** (part p_tête). Même choix que la Physique (R206).
   - c_tête = la chance de la meilleure tête au but de J (`MeilleureTete`) sur Π(Z_J, t), t = d / `passe.lobee_vitesse`. J est posé en Z_J, ballon à sa hauteur de tête (R170 ; sinon `ballon.hauteur_tete`), erreur lue sur `timing`.
   - c_remise = la chance de tir de J2 à sa place, sur la même Π ; 0 si J2 manque ou s'il est à plus de `duel_aerien.portee_tete` de J.
   - **c_tête > c_remise : Q_tête = V(c_tête)**, avec V(c) = c + (1 − c) × reste (R168, avec B(Z_J)). **Sinon : Q_tête = Q_remise.**

B2. **J du pied** (part p_pied). **Q_pied = la plus grande de Q(Z_J, t′) et de Q_remise**, avec t′ = t + `controle.delai` × 0,1 s. Q(Z_J, t′) est la valeur de R141 pour J : tir après contrôle, course ou carte de fond, réception de R174 comprise.

B3. **Un autre partenaire** (part p_autre) : B(Z_J), la carte de fond. Lecture prudente : on ne lui prête ni tir ni remise.

### La note

**note = p_tête × Q_tête + p_pied × Q_pied + p_autre × B(Z_J) − w × p_perdu × Qadv(Z_J) + préférence.**

Appliquée partout où un centre est noté : l'option du porteur, le centre imaginé comme suite d'une passe (R177, 5), les corners et les coups francs envoyés dans la surface (R205, R209).

**Rien n'est compté deux fois.** Chaque vol finit chez une seule personne (A4). J finit **ou** remet, jamais les deux. J tire et ne marque pas : c'est le reste de R168, dans V(c). La pression du centreur est dans E ; celle de J est dans sa tête ou son tir.

- **Pas de reprise de volée** : R185 n'est pas codée. J tire du pied **après son contrôle**, 0,2 s plus tard. R219 ne promet pas un geste que le moteur ne fait pas.
- **Où coder** : `ReussiteDuCentre` (partie A) et `ValeurDuReceveurDuCentre` (partie B), appelées par `CentreVersUnPartenaire` et `CentresDeRemise`. Les tests de contact doivent être **le même code** que la Physique, pas une copie. La trace garde les quatre parts, c_tête, c_remise, Q_tête et Q_pied.
- **Éteinte** : R177, au bit près.
- **Hasard** : aucun tirage ajouté ni retiré ; le choix peut changer, donc la suite du match aussi. **Mémoire** : aucune. **Miroir** : repère de l'équipe.
- **Coût** : 196 vols par candidat, plus 27 visées de tête. À mesurer, surtout dans les suites de R164. Si c'est lourd : réduction exacte (écarter d'avance les joueurs qui ne peuvent couvrir aucun vol), jamais une approximation silencieuse.

### Exemple à la main

Porteur en (92 ; 26) à l'arrêt, sans pression ; J1 en (96 ; 2) ; joueurs à 50 (E = 1), 1,80 m, tête à 2,10 m. d = 24,33 m ; t = 1,62 s. B(Z_J) = 0,0524 ; reste = 0,0036 ; Qadv = 0,0051 ; w = 1. **Posés pour l'exemple** : chance de tir ou de tête de J1 0,12 (donc Q = 0,1232), Q_remise = 0,035. Les p nouveaux sont des estimations à la main : seul le code les calcule.

| Cas | p avant → après | Note aujourd'hui | Partie B seule | **R219 entière** |
|---|---|---|---|---|
| **1. J1 seul**, défenseur le plus proche à 12 m | 0,68 → 0,95 à 1 | 0,022 | 0,082 | **0,117 à 0,123** |
| **2. Un défenseur sur le chemin**, à 5,3 m devant J1 | 0,68 → environ 0,24 | 0,022 | 0,082 | **0,025** |
| **3. Un défenseur au duel**, à 1 m de J1 | 0,34 → environ 0,50 | 0,009 | 0,038 | **0,059** |

**Le cas 2 en détail.** Le défenseur est en (95,1 ; 7,3), à 19 m du centreur, pile sous le vol. Aujourd'hui, il ne compte pas : il lui faudrait 2,1 s pour arriver au point visé, le ballon y est en 1,6 s. Pourtant le ballon passe à 2,10 m de haut à 19,4 m du centreur : il n'a qu'à sauter. Il le coupe dans tous les vols normaux ou courts ; seuls les vols longs (16 % environ) ou très décalés lui échappent. Somme des vols coupés : 0,76. Note : 0,24 × 0,1232 − 0,76 × 0,0051 = 0,025.

**Le même défenseur bouge.** Il court vers son but à 4 m/s, en travers du vol. Quand le ballon arrive à sa hauteur, il est 5 m plus loin et ne peut en rattraper que 2,2. Le chemin s'ouvre : p remonte à 0,95 ou plus, la note à environ 0,12.

**La décision change-t-elle ?**

| Face à | Cas 1 | Cas 2 | Cas 3 |
|---|---|---|---|
| une passe à 0,06 | **Oui : il centre** | **Non**, et c'est voulu : la partie B seule (0,082) l'aurait fait centrer sur le défenseur | Non, de justesse |
| une option à 0,116 (l'écart médian mesuré) | À égalité, au bruit près | Non | Non |
| une attente à 0,20 | Non | Non | Non |

Le centre devient donc un vrai choix quand l'attaquant est libre et le chemin ouvert, et reste refusé quand il est fermé. **Une attente très bien notée le bat encore** : ce n'est pas l'objet de R219.

## 4. Données

Aucune valeur nouvelle, aucun attribut, aucun réglage tactique. Tout est caché au joueur. Réemployées sans changement : `passe.erreur_angle` (2°), `passe.lobee_facteur_erreur` (1,5), `passe.lobee_erreur_distance` (0,08), `passe.lobee_vitesse` (15 m/s), `ballon.hauteur_pied` (1 m), `ballon.hauteur_tete` (2,6 m), `controle.rayon` (1 m), `controle.rayon_surpris` (0,4 m), `duel_aerien.rayon` (1,5 m), `duel_aerien.portee_tete` (15 m), `gardien_provisoire.portee` (1,2 m), `anticipation.reaction_*`, `chasse.marge_lobee` (1 s), `controle.delai` (2 pas), `tir.part_reprise` (0,15), `tete_but.vitesse` (15 m/s, **provisoire, sans source** : L15-7), `tete_but.facteur_dispersion` (1).

| Règle | Propriété | Clé `regles_allumees` | Exige (sinon sans effet) | Agent |
|---|---|---|---|---|
| R219, parties A et B | `AvecValeurDuCentre` | `valeur_du_centre` | R141, R177, R206 (`tete_au_but`) | `tech-moteur-ia`, avec `tech-moteur-physique` pour partager les tests de contact |

Un record `InterrupteursDuLot18(bool ValeurDuCentre = false)`, sur le modèle de `InterrupteursDuLot17`. Balayage : `r219-valeur-du-centre`, dans `LotsAjoutes`. La candidate contient déjà les trois règles exigées. R218 n'est pas exigée.

## 5. Compteurs et mesures avant/après

Hors journal, bloc « Lot 18 (R219) ». **\*** : compté aussi lot éteint.

- (a)\* centres offerts, choisis, reçus, contrés, autres ; en jeu, sur corner, sur coup franc ;
- (b)\* à chaque centre offert : p d'aujourd'hui **et** p de la partie A, avec ses quatre parts ; distance de J1 et de J2 au but ;
- (c)\* à chaque centre refusé : l'option gagnante, sa composante, l'écart ;
- (d) Q_tête, Q_pied, c_tête, c_remise ; choix que R219 a changés ;
- (e)\* **le centreur voit-il juste ?** Pour chaque centre **joué** : p prévu et résultat (reçu, contré, autre), par tranche de p ; geste prévu et geste réel de J1 ; chance prévue et chance lue par la Physique au contact ;
- (f)\* **où le centre est-il coupé ?** Au départ, en route, au point visé, par le gardien, après la chute ;
- (g)\* suite d'un centre : tir de J1, tir d'un autre, but, perte ;
- (h) durée d'un match.

**Mesures**, candidate puis candidate + R219, mêmes graines, 20 au moins ; l'état « avant » est à refaire sur ces graines :

| Mesure | Avant, déjà connu | Après |
|---|---|---|
| Centres offerts ; choisis (graine 1, les deux équipes) | 31 ; 1 | à mesurer |
| Centres par équipe et par match (6 graines) | 1,42 | à mesurer |
| Reçus ; contrés ; autres (6 graines, 17 centres) | 30 % ; 53 % ; 18 % | à mesurer |
| p prévu (graine 1, centres offerts) | 0,56 à 0,68 | à mesurer |
| Tirs ; buts ; corners ; penaltys (6 graines) | 32,2 ; 9,2 ; 1,1 ; 3,0 | à mesurer |
| Têtes au but ; tirs de J1 après un centre | inconnu | à mesurer |

**Contrôle du comportement, par oui ou non** (c'est lui qui juge le lot) :

1. Les centres jugés sûrs arrivent-ils plus souvent que ceux jugés risqués, et à peu près autant que prévu ?
2. L'ailier centre-t-il plus volontiers vers un attaquant libre, chemin ouvert, que vers un attaquant marqué ou caché derrière un défenseur ?
3. J1 fait-il le plus souvent ce que le centreur prévoyait ?
4. La chance de but prévue ressemble-t-elle à la chance au contact ?
5. L'ailier garde-t-il d'autres choix : passer, conduire, dribbler ?
6. Sans personne à viser, le centre reste-t-il absent ?

Un « non » aux contrôles 1, 3 ou 4 est le plus grave : le centreur croirait à un ballon que le moteur ne joue pas. La règle resterait éteinte.

**À annoncer avant de coder** (effets possibles, aucun n'est un critère) : la croyance monte dans certains cas ; les tirs et les buts, déjà trop nombreux, peuvent monter ; la valeur d'une passe vers l'ailier peut changer (R164) ; le point visé des corners et des coups francs aussi.

## 6. Validation : situations S175 à S181

Joueurs à 50, consignes au cran 3, joueurs à l'arrêt sauf mention. Chaque scène a sa variante `sans-regle`. **Si une scène ne montre pas ce qu'elle annonce, on change ses positions, jamais le constat ni la règle.** Base commune : porteur (92 ; 26), J1 (96 ; 2), J2 (94 ; −4), gardien (103 ; 0), un défenseur B4.

| Scène | Mise en place | On doit voir | Sans la règle |
|---|---|---|---|
| **S175** J1 seul | B4 en (97 ; 14) | Presque tout en p_pied ; p plus haut que sans la règle | p = 0,678 ; Q = Q_remise |
| **S176** J1 au duel | B4 en (97 ; 2), à 1 m | p_tête et p_perdu proches ; p plus bas qu'en S175 | p = 0,339 |
| **S177** remise meilleure | S176, J1 au second poteau, angle fermé ; J2 dans l'axe, libre | c_tête < c_remise : Q_tête = Q_remise ; J1 remet à J2 | Q = Q_remise |
| **S178** le centre joué | S176, centre imposé, premier contact imposé à J1 | Le geste réel de J1 est celui prévu | Même geste : la règle ne touche pas la Physique |
| **S179** le chemin fermé | B4 en (95,1 ; 7,3), sous le vol | p nettement sous celui de S175 ; joué 200 fois, B4 touche le premier le plus souvent | p = 0,678, comme si B4 n'existait pas |
| **S180**, **l'autre bouge** | S179, B4 court vers son but à 4 m/s, en travers du vol | p remonte vers celui de S175 | p = 0,678, inchangé |
| **S181** deux attaquants | S176, J2 déplacé en (97 ; −1) | p_autre apparaît ; p plus haut qu'en S176 | p inchangé |

**Tests de sens** :

1. lot éteint : empreintes d'avant au bit près (graine 42 sans option : `6adb.4c65.52ef`) ; R141, R177 ou R206 éteinte : R219 sans effet ;
2. **la croyance est la Physique** : S175, S176, S179 et S180, centre imposé, 1 000 tirages chacune : la part reçue tombe dans la marge d'erreur de p. Un écart désigne un fait de A3 mal lu ou une lecture sans source (L18-8) ; il ne se corrige pas par un facteur ;
3. les quatre parts sont positives et leur somme vaut 1 ;
4. sans erreur de frappe (E = 0), tous les nœuds donnent le même vol ;
5. Q_pied n'est jamais sous Q_remise ; c_tête ≤ c_remise : Q_tête = Q_remise ;
6. un attribut `timing` plus haut, à portée et duel égaux, ne baisse jamais c_tête ;
7. v changé en −v, équipes échangées : mêmes valeurs ; même graine : même match.

## 7. Ordre de travail et critères de fin

1. Compteurs \* d'abord, lot éteint, sur 20 graines. (e) et (f) confirment ou non que les centres sont coupés en route. **S'ils le sont pour une autre raison, on le rapporte avant de coder la suite.** (c) dit ce qui bat le centre : si c'est surtout une attente surévaluée, R219 n'y répond pas.
2. Partie A et test 2 ; puis partie B ; un seul interrupteur à la livraison.
3. S175 à S181, tests de sens.
4. Mesures sur 20 graines ; puis avec R218, si elle est retenue.

**Fini quand** : scènes et tests passent ; le tableau de la section 5 est rempli ; les six contrôles ont leur oui ou leur non, même mauvais ; aucune valeur n'a été changée pour rapprocher un chiffre.

**Pour Raphaël** : regarder S175, puis S179, puis S180. Même ailier, même attaquant. Seul : il centre volontiers. Un défenseur sous le ballon : il renonce. Le défenseur s'en va : il centre de nouveau.

## 8. Ce que le joueur voit, clubs adverses, exemples, cas limites

**Ce que le joueur voit** : un ailier qui lève la tête, centre quand un attaquant est libre et le chemin ouvert, et garde le ballon sinon. Jamais p, Q ni une chance de but.

**Clubs adverses** : même règle, mêmes conditions, à partir des seules positions et vitesses visibles.

**Exemples** (chiffres de la section 3)

1. *Courant.* J1 est seul devant le but : la note passe de 0,022 à environ 0,12. Le centre bat une passe à 0,06, pas une attente à 0,20.
2. *Limite.* Un défenseur est sous le vol : la note reste à 0,025. Rien ne change dans le choix.
3. *Le joueur se trompe.* Il demande beaucoup de centres avec un avant-centre faible de la tête, toujours marqué. L'ailier centre à cause de la consigne, le défenseur gagne les duels. Aucun message ne le lui dit : il le voit dans le match.

**Cas limites**

1. Aucun partenaire dans la surface : pas d'option centre (R177). Un seul attaquant suffit : c'est fréquent en vrai (fiche 14, fait 5).
2. Pas de J2 : c_remise = 0, la tête va au but dès que c_tête dépasse 0. C'est ce que fait la Physique.
3. Le gardien couvre tous les vols : p = 0, la note est négative.
4. p_tête ou p_pied nul : la valeur correspondante n'est pas calculée.
5. Aucune chance de tir pour J1 : V(0) est presque nul. Si c_remise est nulle aussi, Q_tête = Q_remise.
6. Porteur et J2 : inchangé. Selon R146, J2 n'est jamais le porteur.
7. J1 hors-jeu : ce n'est pas un candidat (R177).
8. Portée de tête sous 1 m : il ne joue pas de la tête (R170), il attend le ballon au pied.
9. Situation sans adversaire ni gardien : p_perdu ne vient que des sorties du terrain.

## 9. Hors périmètre

- **Le choix du type de centre** : tendu, haut ou en retrait.
- **La réussite des passes lobées** ordinaires (R38) : même faiblesse possible, non traitée ici.
- **La reprise de volée** (R185) : à spécifier dès que la Recherche a une source.
- **La suite après J1** (R164) : le centre ne compte pas la passe que J1 ferait après son contrôle.
- **Attendre pour centrer** : N* (R144) ne compare que des passes, jamais un centre à venir.
- Valeur de l'attente, seuil d'aile, appels dans la surface (R179), arrivée du ballon sur l'aile (R218).
- **Signalé à la Technique** : dans `LeBallonJoue.cs`, un centre ne dit pas à la Physique qui est visé (seul PASSER porte un partenaire). L'attaquant attendu subit donc le même temps de réaction que les défenseurs. À examiner à part : la partie A lit ce fait tel qu'il est.

## 10. Points sans source et questions pour la Recherche

| N° | Point sans source |
|---|---|
| L18-1 | Pour juger la tête, J1 est posé exactement en Z_J, à sa hauteur de tête maximale ; dans la Physique, il peut rencontrer le ballon un peu avant |
| L18-2 | Au duel, l'adversaire retenu est celui qui atteint le point le premier ; la Physique prend le plus proche au contact |
| L18-3 | Le centreur connaît parfaitement la tête et le tir de son partenaire (choix révisable, ci-dessous) |
| L18-4 | La chance d'une tête repose sur 15 m/s, valeur provisoire (L15-7) |
| L18-5 | Du pied, J1 peut encore valoir la remise immédiate, sans le temps ni le risque de sa passe |
| L18-6 | La part des centres coupés en route, au départ ou au point visé : rien de publié n'a été lu ; le moteur en contre 53 % |
| L18-7 | La dispersion d'un centre (3° et 8 % de la longueur, à 50) et son lien avec la distance : valeurs des passes lobées (J11-3) |
| L18-8 | Chacun continue sa course puis corrige (A2) : lecture simple, la Physique rejoue les courses pas à pas |
| L18-9 | Le centreur prévoit les vols et les courses sans se tromper, comme le tireur connaît sa dispersion (C2-12) |
| L18-10 | Un autre partenaire servi vaut la carte de fond (B3) |
| L18-11 | Le contrôle raté de J1 n'est pas compté dans p : le compteur (e) dira s'il manque |

Questions, par ordre d'utilité :

1. **Où un centre échoue-t-il ?** Contré par le défenseur du centreur, coupé au premier poteau, pris par le gardien, trop long : en quelles parts ? (L18-6)
2. **Réussite d'un centre** selon sa longueur, à monde égal dans la surface, et **dispersion** d'un centre (L18-7, J11-3).
3. **Vitesse d'une tête au but** en match (déjà demandée : L15-7).
4. **Premier geste après un centre reçu** : tête, reprise directe ou contrôle, en quelles parts ?
5. **Un joueur juge-t-il bien ses chances** avant de centrer ? (L18-9)
6. **Définition du « premier contact »** de la fiche 12 (F1), sur l'étude d'origine.

StatsBomb Open Data reste exclu (licence) ; T1, T2 et T4 de la fiche 12 ne servent ici que d'ordre de grandeur, jamais de réglage.

## À VALIDER PAR RAPHAËL

**A. Le centreur connaît-il parfaitement les qualités de son attaquant ?** Le doc ne le dit pas. **Choix révisable, retenu provisoirement le 2026-12-24 (`memoire/questions-tranchees.md`) : oui.**

- Pourquoi : ils s'entraînent ensemble, et c'est déjà ainsi que le moteur juge toutes les passes. Un bon joueur de tête attire donc plus de centres, ce qui donne un effet visible à ton recrutement.
- Autre option : il se trompe un peu, surtout avec une recrue. Plus riche, mais il faudrait alors l'appliquer à toutes les passes, avec une valeur à inventer.
