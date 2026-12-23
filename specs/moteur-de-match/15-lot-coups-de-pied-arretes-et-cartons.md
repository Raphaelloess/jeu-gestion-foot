# Lot 15 « coups de pied arrêtés et cartons » : penalty, corner, coup franc direct, mur, cartons (R202 à R211)

SOURCE : `memoire/seances/2026-12-22-audit-2/qualite-realisme.md` (défauts 6 et 7) ; `recherche/tactique/12-tete-tir-de-premiere-gardien-coups-de-pied-arretes.md` (P1 à P3, G3, C1 à C4, D1, D2, T1 à T6, H1) ; `10-` §2 (départ du gardien) ; `05-jeu-de-tete-tacle-compensation.md` (H1, H2) ; `recherche/statistiques/03-duels-fautes-tacles.md` et `05-table-de-reference-du-moteur.md` (L4, L20, L21, L24, L25) ; chapitre 6 du doc (« Coups de pied arrêtés ») et chapitre 7 ; code lu : `BallonMort.cs`, `DuelsAuSol.cs`, `TirEtGardien.cs`, `JeuDeTete.cs`, `LeBallonJoue.cs`, `LePorteurDecide.cs`, `LeCentreVersUnPartenaire.cs`, `ModeleDuTir.cs`. Règles voisines : specs 01 (R51 à R56, R62 à R67, R82, R85, R86, R109 à R111), 05 (R131 à R135), 08 (R159, R162), 10 (R170 à R173), 11 (R177 à R179), 12 (R186, R187), 13 (R196).

CE QUE LE JOUEUR CHERCHE À FAIRE : qu'une faute dans la surface, un corner ou un coup franc bien placé soit une vraie occasion, et qu'une faute grossière coûte quelque chose.

Écrit le 2026-12-22 par `design-tactique`. Spécification seulement : rien n'est codé ni mesuré. **Aucun chiffre n'est visé.** Les nombres des scènes sont faits à la main ; le code fait foi au dernier chiffre.

## En bref, pour Raphaël

| Ce qu'on a vu | Règle | En une phrase |
|---|---|---|
| Une faute dans la surface devient un coup franc à la limite | **R202** | Penalty : à 11 m, tout le monde dehors, un tireur, un gardien qui choisit son côté. |
| Toute sortie derrière le but donne un six mètres | **R203** | Corner si un défenseur ou le gardien a touché le ballon en dernier. |
| Le gardien capte tous ses arrêts | **R204** | Un arrêt au bout des bras repousse le ballon au lieu de le capter. |
| — | **R205** | Sur corner, les deux équipes se placent, les attaquants courent quand le ballon part, il est centré. |
| Une tête ne vise jamais le but | **R206** | La tête au but, déjà écrite (R178), devient jouable avec des valeurs provisoires. |
| 107 coups francs sur 111 joués au sol, court | **R207** | À portée, le tireur compare le tir et la passe ; le tir passe à côté du mur ou par-dessus. |
| — | **R208** | Un mur de 2 à 5 joueurs couvre la moitié du but côté ballon. |
| — | **R209** | Un coup franc lointain peut être envoyé dans la surface. |
| Aucun carton | **R210** | Jaune ou rouge selon la **nature** de la faute, sans tirage au sort. |
| — | **R211** | Un joueur exclu sort ; son équipe finit à dix. |

Dix interrupteurs éteints, une option `--avec-lot-15`. **Pas de règle pour le hors-jeu piège** : la Recherche n'a rien trouvé (H1). Section 3.7.

C'est la version **automatique** des coups de pied arrêtés. L'éditeur par emplacements du chapitre 6 (courses, combinaisons, tireurs, marquage au choix) viendra par-dessus : aucun de ses réglages n'est promis ici. La décision du 2026-12-10 (« prototype sans corner, penalty ni carton ») est levée par la demande de ce lot, pas par cette spécification.

## 1. Diagnostic (lu dans le code)

1. **Penalty** : `CommettreLaFaute` ramène le lieu sur la limite de la surface (`LieuDuCoupFranc`).
2. **Corner** : `Sortir` donne `six_metres` sans regarder `_dernierToucheur`.
3. **Même corrigée, cette règle donnerait peu de corners.** Tous les arrêts sont captés (`AtteindreLeBut` appelle `Obtenir`), et un tir contré s'arrête à 3 m du bloqueur, **du côté du tireur** (R55). Les deux grandes sources réelles de corners n'envoient donc jamais le ballon derrière la ligne. R204 traite la première. La seconde reste (section 8).
4. **Coup franc** : `LePorteurDecide` appelle les remises avec `seulementLesPasses: true`. Ni tir, ni centre.
5. **Un tir ne peut pas franchir un mur.** Sa trajectoire est droite, sans gravité. Pour être au-dessus de 2,6 m à 9,15 m, il serait à plus de 6 m de haut à 22 m. D'où le vol de R207.
6. **0 hors-jeu** : la Décision écarte tout partenaire hors-jeu avec le test **exact** de la Physique, sur la même photo (R37, R62), et le placement garde 1 m de marge. Personne ne se trompe jamais. Cause probable, non testée.

## 2. Comportements réels reproduits

M : moyenne, f : faible (fiabilité de la source). **SS** : sans source, numéro en section 9.

| N° | Comportement réel | Source | Règle |
|---|---|---|---|
| E1 | Penalty : ballon à 11 m, joueurs hors de la surface, derrière le ballon, à 9,15 m, gardien sur sa ligne. | Lois du jeu, **texte non présent dans `recherche/`** : L15-1 | R202 |
| E2 | Le tireur choisit un côté : gauche 42 %, centre 25 %, droite 33 % des cadrés. | P3 (22 matchs) : **M** | R202 |
| E3 | Le gardien part environ 0,22 s avant la frappe ; le côté se lit à 55-64 % 0,4 s avant et à 80-90 % à l'impact. | Fiche 10 §2 : **M** (330 penaltys), **f** (lecture) | R202 |
| E4 | Au centre, 33 sur 35 marqués ; les deux arrêts viennent d'un gardien resté debout. | P3 : **M** | R202 |
| E5 | Ballon sorti derrière la ligne après un défenseur : corner. | Lois du jeu : L15-1 ; L24 : 4,6 à 5,7 par équipe | R203 |
| E6 | Un gardien repousse les ballons qu'il n'atteint que du bout des doigts. | **SS** L15-4 | R204 |
| E7 | Corner centré : tir au premier contact 20,8 % ; les deux équipes disputent ce contact. | C2 ; H1, H2 (fiche 05) : **M** | R205 |
| E8 | Emplacements : premier poteau, second poteau, point de penalty, retrait, second ballon, couverture ; défense en zone, individuelle ou mixte. | Chapitre 6 du doc | R205 |
| E9 | Têtes : autant de cadrées que du pied (34 contre 33 %) ; presque toutes du centre de la surface. | T1 à T3 : **f à M** | R206 |
| E10 | Coup franc offensif : 18,8 à 24,6 % sont des tirs ; buts surtout entre 20 et 25 m. | D1, D2 : **M** | R207 |
| E11 | Un mur se place à 9,15 m et couvre une partie du but, le gardien l'autre. | Chapitre 6 (« composition du mur ») ; taille **SS** L15-9 | R208 |
| E12 | Jaunes 1,6 à 2,4 par équipe ; rouge tous les 4 à 8 matchs. Le carton dépend de la nature de la faute. | L21 : **M** pour les nombres ; critères : L15-10 | R210 |

## 3. Les règles

**Notations.** Repère de l'équipe qui attaque : u vers le but adverse, L = 105, **d = L − u** (distance à la ligne de but adverse), v en largeur. σ = signe de v du lieu de la remise (+1 si v = 0). Surface : d ≤ 16,5 et |v| ≤ 20,16, **lignes comprises**. n(x) = attribut / 100.

**Le meilleur tireur** (R202, R203, R207) : le joueur de champ présent qui a le plus grand attribut nommé ; à égalité le plus proche du lieu ; puis le plus petit numéro. Choisi au pas du ballon mort. SS : L15-2.

**Placement de remise.** R202, R205, R208, R209 écrivent, au pas du ballon mort, un **plan de remise** dans l'état : pour chaque joueur nommé, sa place. Il ne change plus jusqu'à la remise (pas d'échange de rôles). La Décision lit le plan sur la photo ; `OrganiserLaRemise` prend la place comme cible, à `remise.allure`, sans la repousser par `CibleDeRemise`. Un joueur non nommé garde sa cible d'aujourd'hui. Le plan s'efface au premier contact après la frappe, ou si la période finit.

### 3.1 Penalty

R202. Allumée, dans `CommettreLaFaute` : si le lieu de la faute (avant `LieuDuCoupFranc`) est dans la surface **du fautif**, la remise a la sorte `penalty`, lieu (d = 11 ; v = 0). Vaut pour R82, R172 et R173 : un seul point d'entrée.
1. **Tireur** : le meilleur, attribut `tir`. Pas forcément la victime.
2. **Places.** Gardien : sur sa ligne, au centre (d = 0 ; v = 0). Tous les autres : leur cible habituelle, puis, dans cet ordre : d = max(d ; 16,5 + `remise.marge_surface`) ; si la distance au ballon est inférieure à 9,15 m, d = 11 + √(9,15² − v²). v ne change pas.
3. **Quand** : R67, plus une condition sur le modèle de `EngagementPermis` : chaque joueur qui décide, hors tireur et gardien, est hors de la surface, à 9,15 m ou plus, et derrière le ballon ; le gardien est sur sa ligne (marge `MargeDeLEngagement`).
4. **Geste** : TIRER, seule option. Aucune passe.
5. **Visée** : colonne tirée dans le flux `decision` : gauche, centre, droite **du tireur**, selon `penalty.part_*` (E2). Dans cette colonne, bande et vitesse de plus grande somme (R187, 1 à 3) ; puis le point, tiré comme dans R187. R187 éteinte : même code, elle n'est lue qu'ici. Pression et course nulles. Trajectoire, dispersion et montée : R54, R131, R159.
6. **Gardien** : il choisit un côté **avant** la frappe. C'est R162, rallumée pour cette seule sorte même si R186 est allumée. Un tirage `physique`, avec les notations de R135 (t_g, t_r, r0, r_p, v_p, τ_p) et δ = `gardien.depart_anticipe` :
   - *ballon hors des bras* (|v_b − v_G| > r0) : bon côté avec la chance q de R162. Bon : τ = t_g + δ. Mauvais : τ = t_g − t_r − δ. Portée C = r0 si τ ≤ 0, sinon min(r_p ; r0 + v_p × τ). Arrêt si Δ ≤ C ;
   - *ballon au centre* (|v_b − v_G| ≤ r0) : côté à 1 chance sur 2. Le corps, de demi-longueur r0, s'est déplacé de min(r_p − r0 ; v_p × (t_g + δ)) de ce côté. Arrêt si le ballon est à r0 ou moins de ce nouveau centre (largeur et hauteur) ;
   - la course latérale de R135 (3 m/s **après** le plongeon) ne joue pas : un gardien qui plonge a quitté le sol. SS : L15-3. R196 ne joue pas : il est à l'arrêt.
7. Après le tir : arrêt (R204 si allumée), but ou sortie, comme tout tir. Le ballon repoussé est jouable par tous ; le tireur attend `controle.delai_passeur` comme après toute frappe.
- Journal : `ballon_mort` (issue `faute`), `remise_en_jeu` (sorte `penalty`), `tir` avec le champ `remise` = `penalty`. Le champ n'est écrit que si la règle est allumée.
- *Vérifié à la main* (tout à 50, 23 m/s, t_g = 0,478 s ; r0 = 0,90 ; r_p = 1,91). Bon côté : le point à 1,63 m est arrêté (Δ 1,73), ceux à 2,44 et 3,25 m entrent. Mauvais côté : C = 1,45, tout entre. Soit **environ 70 % de buts et 26 % d'arrêts**. Le réel donne 75 à 90 % et 7 à 26 % : c'est un peu bas. On ne corrige pas la valeur ; la première cause à chercher est q, interpolé (CD-11).
- Éteinte : coup franc sur la limite.

### 3.2 Corner

R203. **Qui sort le ballon.** Allumée, dans `Sortir`, ligne de but, hors du cadre (ou au-dessus de la barre) : si `_dernierToucheur` est de l'équipe qui défend ce but, **gardien compris**, remise `corner` pour l'autre équipe, lieu (d = 0 ; v = ±34), côté du signe de v de la sortie (+ si v = 0). Sinon, ou sans dernier toucheur : six mètres.
1. Issue de `ballon_mort` inchangée (`sortie_de_but`) ; `equipe_remise` et la `sorte` de la remise disent le corner.
2. Tireur : le meilleur, attribut `passe`.
3. Pas de hors-jeu direct : ajouter `corner` à **chaque** test « touche ou six mètres » : `Signaler` (`LeBallonJoue.cs`), `LePorteurDecide.cs`, `FermerLesLignes.cs`, `Lot13.cs`. Une seule fonction commune, pour que Décision et Physique ne divergent pas.
4. R205 éteinte : corner joué comme une remise d'aujourd'hui (une passe).
- Un but contre son camp reste un but (R64).
- Éteinte : R63.

R204. **L'arrêt au bout des bras repousse.** Allumée (sans effet sans R135), pour **tout** arrêt :
1. Δ ≤ r0 : capté, comme aujourd'hui.
2. Δ > r0 : repoussé. e = (Δ − r0) / (C − r0), entre 0 et 1, C étant la portée qui a servi à décider l'arrêt (R135, R162 ou R196) ;
3. le ballon part du point de contact, à la vitesse `arret.part_vitesse` × celle du tir, vitesse verticale nulle, puis redevient un ballon libre (R12 à R15) ;
4. direction au sol : vers l'extérieur du but, du côté signe(v_b − v_G), **1** en largeur pour **(2e − 1)** en profondeur vers la ligne de but. Contact franc (e proche de 0) : il revient en jeu à 45°. Bout des doigts (e proche de 1) : il file derrière la ligne ;
5. **jamais de but par le gardien** : si cette droite coupe la ligne de but à moins de 3,66 + 0,5 m du centre, on vise ce point-là.
6. Ligne `arret`, issue `repousse` ; le gardien devient `_dernierToucheur` ; la frappe est close ; R57 envoie les chasseurs comme sur un ballon dévié. Les mesures comptent `capte` et `repousse` comme arrêts, et les deux tirs comme cadrés.
- Sans tirage. **SS** : L15-4 (seuil r0, angle, vitesse). C'est la règle la moins appuyée du lot : point A.
- Éteinte : tout est capté.

R205. **Se placer, courir, centrer.** Allumée (sans effet sans R203).

*Attaque.* Les neuf joueurs de champ autres que le tireur sont rangés par portée de tête décroissante (R85, `Portee`) ; à égalité, le plus proche du but adverse, puis le numéro. Les cinq premiers vont dans la surface, les deux suivants à l'entrée, les deux derniers couvrent. Dans chaque groupe, chaque point, dans l'ordre, prend le joueur le plus vite rendu (méthode de R179). SS : L15-5.

| Groupe | Point d'arrivée (d ; v) | Départ |
|---|---|---|
| Surface | P1 premier poteau (5,5 ; σ 3,66) | le même v, d + 5,5 |
| Surface | P2 second poteau (5,5 ; −σ 3,66) | idem |
| Surface | P3 point de penalty (11 ; 0) | idem |
| Surface | P4 milieu (8,25 ; 0) | idem |
| Surface | P5 retrait (11 ; −σ 9,16) | idem |
| Entrée, second ballon | (20 ; 0) et (20 ; σ 9,16) | sur le point |
| Couverture | (52,5 ; ±9,16) | sur le point |

Au pas de la frappe, chacun des cinq court vers son arrivée, allure 1, motif `appel_surface`. 5,5 m départ arrêté : 1,7 s à 50 ; le ballon vole 2,1 à 2,5 s : ils arrivent lancés avant lui. Le chapitre 7 le demande : « chacun rejoint son départ, puis court à la frappe ».

*Défense.* Repère du but gardé, σ du même côté. Le gardien garde sa règle. Les dix autres :

| Rôle | Nombre | Place | Qui, dans cet ordre de choix |
|---|---|---|---|
| Devant | 1 | (52,5 ; 0) | le plus proche du but adverse |
| Zone | 3 | (5,5 ; σ 3,66), (5,5 ; 0), (5,5 ; −σ 3,66) | les plus grandes portées de tête |
| Marquage | 4 | 1 m côté but de l'adversaire marqué, **à sa place réelle à chaque pas** | les portées suivantes, contre les quatre plus grandes portées des cinq attaquants de surface, dans l'ordre |
| Premier poteau | 1 | (0,5 ; σ 3,66) | le plus proche des deux restants |
| Entrée | 1 | (16,5 ; 0) | le dernier |

Le marquage suit l'homme : l'attaquant court, le marqueur court avec lui (S156). C'est la défense « mixte » du chapitre 6. SS : L15-6.

*Quand.* R67, et tous les joueurs du plan à leur place de départ (marqueurs exceptés, leur cible bouge), ou `remise.attente_max` pas écoulés. L'horloge de jeu effectif est arrêtée : attendre ne coûte rien.

*Le centre.* Le tireur évalue un centre vers chacun des cinq **points d'arrivée**, comme R177 (p_vol × p_contact, note, plus petit numéro à égalité), avec Z_J = le point au lieu du point D de R38, et sans la condition d'aile. Il joue le mieux noté, geste CENTRER. Un gardien qui peut y être avant le ballon annule ce point (R177, 2). Aucun point possible : une passe, comme aujourd'hui. Puis R57, R85, R109 à R111, R170, R171, R206 jouent sans retouche.
- **Pas de corner court** : son choix est une consigne du chapitre 6, et sa part réelle n'est pas sourcée.
- Éteinte : remise d'aujourd'hui.

### 3.3 La tête au but

R206. **R178 devient jouable.** Même règle, même interrupteur `tete_au_but` (spec 11, R178, points 1 à 3), pour toutes les têtes, pas seulement sur corner. Ce lot fournit les deux valeurs qui bloquaient :
- `tete_but.vitesse` = **15 m/s** : la vitesse du ballon centré (`passe.lobee_vitesse`), que la tête redirige. **Provisoire, SS** : L15-7. La seule mesure (T6 : 4,9 à 8,3 m/s) vient d'un laboratoire et d'amateurs ; la fiche écrit qu'elle n'est pas la vitesse d'une tête au but ;
- `tete_but.facteur_dispersion` = **1** : une tête cadre autant qu'un pied (T1, T3). Sens **f à M**, valeur déduite.
- Le refus de `RefuserLesReglesPasCodees` et son test (`TestsDuJeuOuvert.cs`) changent pour R178 seulement ; R185 reste refusée. `--avec-jeu-ouvert` seule n'allume toujours pas R178.

### 3.4 Coup franc

R207. **Tirer directement.** Allumée : coup franc né d'une **faute** (pas d'un hors-jeu : indirect) dont le lieu est à `tir.distance_max` (35 m) ou moins du centre du but.
1. Tireur : le meilleur, attribut `tir`, au lieu de la victime. Plus loin : la victime.
2. `CasRemise` note le tir **en plus** des passes, avec les mêmes bruits que R31 et R32 ; il prend la meilleure note. Aucune part de tirs n'est imposée.
3. **Vol avec gravité**, pour ce tir seulement. Vitesse de départ V = 0,6, 0,8 ou 1 × v_max (R134). Pour viser à la distance D la hauteur H, angle le plus bas :
   tan θ = [V² − √(V⁴ − g (g D² + 2 H V²))] / (g D). Racine négative : cette vitesse n'existe pas pour ce point.
   Hauteur à la distance x : x tan θ − g x² / (2 V² cos² θ). Vitesse au sol constante V cos θ.
4. Dispersion (R131), montée (R159), pied : ceux d'un tir, pression et course nulles, appliqués à l'angle de départ.
5. Contre, cadre, arrêt : règles de R55, R56 et R135, mais la **hauteur et le temps** se lisent sur cette courbe. Le contre garde rayon 0,5 m et hauteur 2,6 m (un homme qui saute). La Décision estime avec la même fonction que la Physique (`ModeleDuTir`), mur compris.

| Coup franc de face, visée H = 2,03 m, tireur à 50 | Hauteur au mur (9,15 m) | Durée |
|---|---|---|
| 17 m, 18,4 m/s | 2,31 m : **dans le mur** | 1,00 s |
| 22 m, 23 m/s | 2,05 m : **dans le mur** | 1,00 s |
| 22 m, 18,4 m/s | 2,95 m : **passe** | 1,33 s |
| 25 m, 18,4 m/s | 3,49 m : **passe** | 1,55 s |
| 22 m, 13,8 m/s | n'atteint pas le point | — |

   Frapper fort, c'est tirer à côté du mur ; passer par-dessus, c'est laisser du temps au gardien. Le compromis naît de la physique. Pas de courbure (effet) : L15-8.
- Éteinte : passes seulement.

R208. **Le mur.** Allumée : coup franc de faute à 35 m ou moins. L'équipe qui défend place n joueurs à **9,15 m** (`engagement.rayon_rond`), sur la perpendiculaire à la ligne ballon–centre du but.
1. Largeur à couvrir ℓ : à 9,15 m du ballon, l'écart entre la droite ballon–poteau le plus proche et la droite ballon–centre du but, mesuré sur cette perpendiculaire.
2. n = ℓ / `mur.ecartement` arrondi au-dessus, entre 2 et 5. De face : 17 m → 4 ; 22 m → 4 ; 30 m → 3. De côté, l'angle se ferme : moins d'hommes.
3. Premier homme sur la droite du poteau proche, les autres tous les 0,5 m vers le centre. Poteau proche : le plus proche du ballon ; ballon au centre, côté v positif.
4. Qui : les joueurs de champ les plus vite rendus, le premier désigné étant le premier homme. d ramené à 0 si la place tombe derrière la ligne.
5. Remise jouée quand le mur est en place, ou à `remise.attente_max`. Le mur tient jusqu'au premier contact, puis le plan s'efface.
- Les adversaires hors du mur restent à `remise.distance_adverse` (9 m), inchangée.
- SS : L15-9. Éteinte : pas de mur ; R207 joue alors sans lui.

R209. **Le coup franc envoyé dans la surface.** Allumée : coup franc (faute ou hors-jeu) à 45 m ou moins du but (d ≤ 45), non joué en tir.
1. Cinq attaquants, choisis comme en R205, se placent à la hauteur du dernier défenseur de champ moins `placement.marge_hors_jeu`, sans dépasser d = 5,5, aux v : σ 9,16 ; σ 3,66 ; 0 ; −σ 3,66 ; −σ 9,16. À la frappe ils courent vers P1 à P5.
2. Le tireur note **en plus** des passes (et du tir de R207) un centre par point, comme en R205. **Le hors-jeu s'applique** : seuls les joueurs en jeu à la frappe comptent.
3. La défense garde ses règles (ligne, marquage).
- SS : L15-11 (45 m, cinq joueurs). Éteinte : passes au sol ou lobées d'aujourd'hui.

### 3.5 Cartons

R210. **Le carton suit la nature de la faute.** Allumée, dans `CommettreLaFaute`, après la ligne `faute`, **sans aucun tirage**. On compte B = les joueurs de champ de l'équipe fautive, hors fautif, plus près de leur but que la victime, au pas de la faute.

| Ordre | Cas | Carton |
|---|---|---|
| 1 | **Occasion nette détruite** : la victime (ou son équipe) avait le ballon, à 35 m ou moins du but, B = 0 | **Rouge** ; **jaune** si la faute donne un penalty (R202) |
| 2 | **Par derrière** : le défenseur était dans le dos de la victime (`DeDos`, la donnée de R82) | **Jaune** |
| 3 | **Attaque prometteuse arrêtée** : la victime avait le ballon, dans le dernier tiers (d ≤ 35), B ≤ 2 | **Jaune** |
| 4 | Le reste | Rien |

1. Un seul carton par faute, le premier cas rempli. Une faute aérienne (R173) n'entre que dans le cas 4 : personne n'a le ballon.
2. Deuxième jaune du même joueur dans le match : rouge.
3. Ligne `carton`, issue `jaune`, `deuxieme_jaune` ou `rouge`, avec le `motif`. Les cartons vivent dans l'état du match et passent la mi-temps.
4. Arbitre neutre : la sévérité (chapitre 7) viendra plus tard. L'avertissement ne change pas le comportement du joueur : SS, L15-10.
- **SS** : L15-10. Les critères reprennent l'esprit de la Loi 12 (occasion nette, attaque prometteuse, faute dangereuse), **sans que le texte soit dans `recherche/`** ; les seuils (0, 2, 35 m) sont des lectures. Aucune part « cartons par faute » n'y entre.
- Éteinte : aucun carton.

R211. **L'exclu sort.** Allumée (sans effet sans R210) : au pas du rouge, après toutes les lignes du pas, le joueur quitte le terrain.
1. Il est retiré de `etat.Joueurs` **entre deux pas**, jamais pendant : la photo et l'état gardent le même ordre. `_controlesRates` et tout tableau indexé par rang sont retaillés. Toute mémoire qui le nomme est vidée : éliminations, désignation, anticipation, ballon disputé, plan de remise, dernier porteur. `_dernierToucheur` garde sa référence (journal), et aucun `RangDe` ne doit être appelé sur lui.
2. Il ne peut pas être le tireur : c'est le fautif.
3. Son équipe **ne se réorganise pas** : son poste reste vide, les autres gardent leurs places. SS, L15-12. Le remaniement est une décision du joueur (remplacements : hors lot).
4. Un gardien ne peut pas être exclu : il ne commet pas de faute dans ce moteur.
5. Le journal des positions contient un joueur de moins : à vérifier dans la visionneuse par `tech-affichage-match`.
- Éteinte : le carton est écrit, le joueur reste.

### 3.6 Ordre

Dans `CommettreLaFaute` : ligne `faute`, carton (R210), sorte et lieu (R202), tireur, plan (R208, R209), exclusion en fin de pas (R211). **Tirages ajoutés** : penalty (colonne et point dans `decision`, côté dans `physique`) ; coup franc (bruits des options nouvelles) ; tête au but (z2). Corner, mur, cartons : aucun.

### 3.7 Hors-jeu piège : pas de règle

La fréquence de la ligne qui monte exprès est « non trouvée » (H1). Rien ne dit qui commande la montée, ni quand. Écrire une règle serait l'inventer. Les 0 hors-jeu ont une autre cause probable (section 1, point 6) : passeur et receveur lisent la ligne sans erreur. Une erreur de lecture serait la vraie règle ; elle demande une source (question 6). Ce lot ajoute seulement le compteur (h).

## 4. Données

| Réglage (`agents.json`) | Valeur | Type, bornes | Source |
|---|---|---|---|
| `penalty.part_gauche` | 0,42 | part, 0 à 1 | P3, **M** (cadrés, 22 matchs) |
| `penalty.part_centre` | 0,25 | part ; la droite est le reste (0,33) | P3, **M** |
| `remise.marge_surface` | 0,5 | m, ≥ 0 | SS, L15-1 |
| `remise.attente_max` | 300 | pas, ≥ `remise.delai` | SS, L15-5 |
| `arret.part_vitesse` | 0,4 | part, 0 à 1 | SS, L15-4 |
| `tete_but.vitesse` | 15 | m/s, > 0 | SS provisoire, L15-7 |
| `tete_but.facteur_dispersion` | 1 | facteur, ≥ 1 | T1, T3, déduit |
| `mur.ecartement` | 0,5 | m, > 0 | SS, L15-9 |

Points, distances des Lois (11 m ; 9,15 m ; 5,5 m ; 16,5 m), seuils de R210 et 45 m de R209 : constantes nommées dans le code. Tout est **caché** au joueur. Aucun attribut nouveau, aucun réglage tactique nouveau.

| Règle | Propriété | Clé `regles_allumees` | Exige (sinon sans effet) | Agent |
|---|---|---|---|---|
| R202 | `AvecPenalty` | `penalty` | R135 | physique (faute, gardien), ia (visée, places) |
| R203 | `AvecCorner` | `corner` | — | physique |
| R204 | `AvecArretRepousse` | `arret_repousse` | R135 | physique |
| R205 | `AvecPlacementSurCorner` | `placement_sur_corner` | R203 | ia |
| R206 | `AvecTeteAuBut` (existe) | `tete_au_but` (existe) | R133 | physique |
| R207 | `AvecCoupFrancDirect` | `coup_franc_direct` | R133 | physique (vol), ia (choix) |
| R208 | `AvecMur` | `mur` | — | ia |
| R209 | `AvecCoupFrancDansLaSurface` | `coup_franc_dans_la_surface` | — | ia |
| R210 | `AvecCartons` | `cartons` | — | physique |
| R211 | `AvecExclusion` | `exclusion` | R210 | physique, boucle |

`physique` = `tech-moteur-physique`, `ia` = `tech-moteur-ia`. Un record `InterrupteursDuLot15`, sur le modèle de `InterrupteursDuLot14` (R178 y est rappelée, pas dupliquée). `SortesDeRemise` (`LectureDesSituations.cs`) accepte `penalty` et `corner`.

**Option** `--avec-lot-15` : les dix. Refusée sans les onze options `--avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic --avec-valeur-de-la-possession --avec-contacts-et-duels --avec-jeu-ouvert --avec-lot-12 --avec-lot-13 --avec-lot-14`, avec la commande entière dans le message. `match`, `rejouer` et `lot --differencie` l'acceptent ; un test le vérifie. Le programme `mesure_valeur_de_la_possession` accepte chaque règle séparément (`+202` … `-211`, `l15` pour les dix).

## 5. Compteurs et auto-évaluation

Hors journal, bloc « Lot 15 (R202 à R211) ». Ceux marqués * sont **comptés aussi lot éteint**.
- (a)* fautes dans la surface du fautif ; penaltys tirés : colonne, côté du gardien, but, arrêt, à côté.
- (b)* fautes par cas de R210 (occasion nette, de dos, attaque prometteuse, reste) ; cartons.
- (c)* sorties derrière la ligne selon le dernier toucheur : attaquant, défenseur (tacle, tête, contrôle raté), gardien.
- (d)* arrêts à Δ ≤ r0 et au-delà ; après `repousse` : corner, repris par l'attaque, par la défense, but dans les 5 s.
- (e) corners : point visé, premier contact (attaque, défense, gardien, personne), tir au premier contact, tir et but dans les 10 s, contre-attaque.
- (f) têtes au but : distance, cadrées, buts, venues d'un corner, d'un coup franc, du jeu.
- (g) coups francs à 35 m ou moins : tir, centre, passe ; tirs par-dessus et à côté du mur, contrés ; buts par distance.
- (h)* passes vers un partenaire à moins de 1 m de la limite du hors-jeu ; passes écartées pour hors-jeu.
- (i) minutes jouées à dix ; joueurs l'un sur l'autre (moins de 0,5 m) sur penalty et corner, hors mur.

**Contrôle du comportement, par oui ou non** : sur un penalty, personne dans la surface à la frappe ? sur un corner, les deux équipes disputent-elles le premier contact ? un coup franc de face à 22 m donne-t-il parfois un tir, parfois un ballon dans la surface ? un carton se comprend-il en regardant l'action ?

**Après coup ; on compare, on ne règle rien.** « Lot 14 » : `base`, graines 3 à 12.

| Mesure | Réel | Lot 14 | Si l'écart est grand, chercher dans |
|---|---|---|---|
| L24 corners par équipe | 4,6 à 5,7 | 0 | (c), (d), puis le tir contré (section 8) |
| Corner : tir dans la séquence | 26 à 39 % (C2, C3) | — | (e), p_contact |
| Corner : but dans la séquence | 2,6 à 4,1 % (C2, C3) | — | (f), conversion générale |
| Penalty marqué, arrêté | 75 à 90 %, 7 à 26 % (P1) | — | (a), q |
| Coup franc offensif tiré | 19 à 25 % (D2) | 0 | (g), valeur des passes |
| Coup franc direct marqué | 2,4 à 3,4 % (D1, D2) | — | (g), dispersion |
| L21 jaunes, rouges par équipe | 1,6 à 2,4 ; 0,08 à 0,12 | 0 | (b) |
| L20 fautes par équipe | 10,7 à 13 | 9,35 ± 1,23 | hors lot |
| L25 hors-jeux | 2,3 à 3,2 (f) | 0 | (h) ; hors lot |
| L4 buts par tir, dans et hors surface | 14,7 % ; 4,2 % | 49,3 % ; 25,6 % | hors lot |
| L3 buts par équipe | 1,2 à 1,5 | 12,55 ± 1,19 | R204 peut en ajouter (secondes balles) |

**À annoncer avant de coder** :
- **Les buts monteront sans doute.** Le lot ajoute des occasions à un moteur qui marque déjà dix fois trop. Un but sur corner ou coup franc trop fréquent viendra d'abord de cette conversion générale.
- **Les corners resteront probablement trop rares**, tant qu'un tir contré ne peut pas partir derrière la ligne.
- **Les cartons peuvent être trop nombreux ou trop rares** : la part des fautes de dos n'a jamais été relevée. Compteur (b) d'abord. Si l'écart est grand, on cherche les critères, on n'ajoute pas un tirage pour tomber juste.

## 6. Validation : situations S153 à S162

Tout à 50, crans 3, toutes les règles d'avant allumées ; A attaque vers u = 105. Chaque scène a sa variante `sans-regle`. **Si une scène ne montre pas ce qu'elle annonce, on change ses positions, jamais le constat ni une valeur.**

**S153 « penalty » (R202).** Faute imposée de B4 sur A10 en (94 ; 5) ; A9 a `tir` 70.
- Lieu (94 ; 0) ; tireur A9, pas la victime ; à la frappe, les 20 autres joueurs hors de la surface, à 9,15 m ou plus ; `tir` avec `remise` = `penalty`.
- Point (1,63 ; 0,41) sans erreur, 23 m/s : bon côté, arrêt (Δ 1,73 contre 1,91) ; mauvais côté, but (1,45). Point (0 ; 0,41) : but, le gardien est parti (1,17 contre 0,90).
- `limite` : faute en (88,5 ; 20,16) : penalty. `dehors` : (88,4 ; 0) : coup franc. `sans-regle` : coup franc en (88,5 ; 5).

**S154 « corner ou six mètres » (R203).** Ballon poussé derrière la ligne en v = 12. Dernier toucheur B4 : corner en (105 ; 34). A9 : six mètres. Gardien B1 : corner. Aucun : six mètres. v = −12 : (105 ; −34). S25 inchangée règle éteinte.

**S155 « capté, repoussé » (R204).** Tir imposé de (87 ; 0) à 23 m/s, sans erreur, gardien prêt en (104 ; 0), 17 m : 0,74 s, C ≈ 2,96 m.
- Ballon à 0,5 m de lui en largeur, h 1,22 : Δ 0,55 : `capte`.
- À 2,44 m, h 1,22 : Δ 2,45, e = 0,75 : `repousse`, 1 en largeur pour 0,5 vers la ligne : il la coupe vers v = 4,4 : **corner** (avec R203).
- À 1,3 m : Δ 1,32, e = 0,20 : il revient en jeu ; A9, à 4 m, court dessus : **l'autre joueur bouge**.

**S156 « le corner » (R205 ; l'autre bouge).** Corner de A en (105 ; 34).
- À la frappe : cinq A au départ, trois B en zone, quatre marqueurs à 1 m, un B au premier poteau, un B au rond central.
- Vols : P1, 30,8 m, 2,06 s ; P3, 35,7 m, 2,38 s ; P2, 38,1 m, 2,54 s. A9 (P3) part de d = 16,5 et y est en 1,7 s ; son marqueur, qui réagit à sa place réelle, court avec lui et reste à 1 m côté but ou un peu en retard.
- Gardien posté à 1 m devant le centre de sa ligne : il peut être en P2 en 2,25 s environ (0,7 s de réaction, 4,8 m) : **P2 n'est pas choisi**.
- Premier contact : `duel` aérien ou tête seule. `sans-regle` : passe courte. `presse` : un attaquant de surface figé loin : la remise part à 300 pas.

**S157 « la tête au but » (R206).** S126 de la spec 11, jouée telle quelle, avec 15 m/s. Tête à 9 m du but : 0,6 s de vol. `sa-surface` : dégagement inchangé.

**S158 « le mur » (R207, R208).** Faute de B6 sur A8 en (83 ; 0), 22 m, visée imposée sans erreur.
- Mur de 4 : v = 1,52 ; 1,02 ; 0,52 ; 0,02, à 9,15 m.
- Visée (2,44 ; 2,03) côté mur, 23 m/s : contré (2,05 m de haut). 18,4 m/s : passe (2,95 m), 1,33 s : le gardien a le temps. Visée (−2,44 ; 2,03), 23 m/s : passe à côté du mur.
- `loin` : 40 m : ni mur ni tir. `hors-jeu` : coup franc né d'un hors-jeu : aucun tir direct. `sans-regle` : une passe de la victime.

**S159 « le coup franc dans la surface » (R209 ; l'autre bouge).** Faute en (70 ; 20), d = 35 ; à 40 m du centre du but, donc pas de tir. Cinq A à hauteur de la ligne de B, en jeu. À la frappe ils courent, la ligne de B recule avec eux. Les centres sont dans les notes ; un A placé hors-jeu n'y est pas.

**S160 « le carton » (R210).** Fautes imposées de B4 sur le porteur A10.

| Faute | B | Constat |
|---|---|---|
| (85 ; 0), de face, aucun défenseur derrière | 0 | rouge |
| (92 ; 0), aucun défenseur derrière | 0 | penalty et jaune |
| (50 ; 0), de dos | 4 | jaune |
| (80 ; 10), de face | 2 | jaune |
| (50 ; 0), de face | 4 | rien |
| deuxième jaune de B4 | — | rouge, `deuxieme_jaune` |

**S161 « à dix » (R211).** Après le rouge de B4 : 21 joueurs au pas suivant, le match continue jusqu'au bout, aucun autre joueur ne prend sa place. Même photo, même suite.

**S162 « les scènes d'avant tiennent »** : S24 à S27, S34, S42, S50, S79, S85 à S87, S95 à S102, S126 à S129, S140 à S142, S147 à S151 rejouées avec le lot. S34 (variante surface) et S25 changent : c'est voulu, et seulement là. Tout autre constat perdu est expliqué par ablation avant tout code de plus.

**Tests de sens** :
1. Tout éteint : les empreintes du LISEZMOI au bit près : sans option `6adb.4c65.52ef` (graine 42), `6902.564c.223a` (18) ; jusqu'au lot 14 `8cc6.783c.62e7`, `3cc4.300d.399a`. S01 à S152 inchangées. Aucun test affaibli, sauf celui du refus de R178, récrit.
2. Chaque interrupteur seul ne change que ce qu'il nomme ; sans la règle exigée, aucune différence.
3. Penalty : jamais un joueur dans la surface à la frappe hors tireur et gardien ; meilleur `reflexes` ou `anticipation` : jamais moins d'arrêts, à tirages égaux.
4. Arrêt repoussé : jamais un but par le ballon repoussé lui-même ; le nombre d'arrêts d'un tir donné ne change pas, seule l'issue change.
5. Vol de R207 : la Décision et la Physique donnent la même hauteur au mur et au but, au bit près ; g → 0 redonne le tir droit.
6. Mur : n ne grandit jamais quand le ballon recule sur le même axe, au-delà de 17 m.
7. Cartons : aucun tirage consommé ; deux matchs identiques jusqu'à la première faute sanctionnée.
8. Miroir des deux équipes : exact. Miroir gauche-droite : exact **si on échange aussi** `penalty.part_gauche` et la part droite.

## 7. Ordre de travail et critères de fin

1. **Compteurs * d'abord, lot éteint** (`base` graines 3 à 12, `differencie` graines 1 à 20) : combien de fautes dans la surface, de sorties par un défenseur, d'arrêts au-delà de r0, de fautes par cas de R210. Aucun cas de penalty en 30 matchs, ou presque toutes les fautes de dos : le dire avant de coder R202 ou R210.
2. **Code** : R203, R204 (physique) ; R202 ; R206 ; R205 ; R208, R207 ; R209 ; R210, puis R211 en dernier (il touche la liste des joueurs, le plus risqué).
3. **Mesure cumulée** : L0 = jusqu'au lot 14 ; L1 = + R203, R204 ; L2 = + R202 ; L3 = + R205, R206 ; L4 = + R207 à R209 ; L5 = + R210, R211. Puis L5 sans chacune.
4. **Textes** dans la même tâche : en-têtes de `BallonMort.cs`, `DuelsAuSol.cs`, `TirEtGardien.cs`, `JeuDeTete.cs`, `LePorteurDecide.cs`, LISEZMOI ; `specs/modele-de-donnees.md` (clés, sortes de remise, ligne `carton`, issue `repousse`, plan de remise) par `design-technique`.

**Fini quand** : `cd jeu && ./simu verifier` est vert en entier ; S153 à S162 montrent leurs constats ; L0 à L5 sont au LISEZMOI avec leurs intervalles à 95 % ; le contrôleur de réalisme répond par oui ou non, sur deux matchs, aux quatre questions de la section 5 ; chaque écart qui reste a une cause nommée.

## Ce que le joueur voit, clubs adverses, exemples, cas limites

**Ce que le joueur voit.** En visionneuse : la surface qui se vide pour un penalty, deux paquets de joueurs qui courent sur un corner, un mur, un joueur en moins. Au journal : « corner », « penalty », « carton jaune, par derrière ». Jamais une chance de marquer ni une portée de gardien.

**Les clubs adverses** suivent les mêmes règles, avec les mêmes choix automatiques.

**Trois exemples.**
1. *Cas courant (S155, S156)* : tir à 17 m, le gardien le sort du bout des doigts. Corner. Le tireur évite le second poteau, que le gardien peut atteindre, et cherche le point de penalty.
2. *Cas limite (S160)* : dernier défenseur, faute à 13 m du but. Penalty et jaune, pas rouge.
3. *Le joueur se trompe* : il aligne un défenseur agressif qui a déjà un jaune. Une faute de dos au milieu du terrain, sans danger : il finit à dix, avec un trou à ce poste.

**Cas limites.**
- Fin de période pendant une remise : elle n'est pas jouée, comme aujourd'hui, penalty compris. Le prolonger demande le texte des Lois (question 1).
- Équipe à effectif réduit (situation, exclusion) : les rôles se remplissent dans l'ordre des tableaux, les derniers restent vides. Pas de tireur possible : R65, la remise attend.
- Victime dans la surface, contact juste dehors : c'est le lieu écrit dans `faute` qui compte.
- Coup franc à moins de 9,15 m de la ligne de but, sur le côté : le mur se serre sur la ligne.
- Plus de 5 exclus : arrêt du match, non traité ; le compteur (i) le signale.

## 8. Hors périmètre, et pourquoi

- **Tir contré qui part derrière la ligne** : grande source de corners. R55 pose le ballon à 3 m vers le tireur ; aucune source ne dit où il va (question 3). Spécifié depuis au lot 16 (R217), avec un rebond marqué « sans source » en attendant la réponse.
- **Éditeur par emplacements, combinaisons, écrans, corner court, choix des tireurs, six mètres et touches travaillés** : chapitre 6, étape 6 complète.
- **Hors-jeu piège** : 3.7. **Avantage, sévérité de l'arbitre, main, simulation, remplacements, suspensions** : chapitre 7 et vie du club.
- **Effet (courbure)**, gardien masqué par le mur, mur qui saute ou se troue.
- **Faute sur le porteur arrêté par un corps**, maillot tiré : spec 10, inchangée.

## 9. Points sans source et questions pour la Recherche

- **L15-1** distances et critères des Lois, texte non lu ; marge de 0,5 m. **L15-2** le tireur est le meilleur à l'attribut nommé. **L15-3** plongeon sans course après ; côté à 1 sur 2 sur un ballon au centre ; un gardien ne reste jamais debout. **L15-4** seuil, angle et vitesse du ballon repoussé. **L15-5** cinq attaquants dans la surface, choix par portée de tête, élan de 5,5 m, 30 s d'attente. **L15-6** répartition 3 en zone, 4 au marquage. **L15-7** vitesse d'une tête au but. **L15-8** coup franc sans effet. **L15-9** mur : moitié du but, 0,5 m par homme, 2 à 5. **L15-10** seuils des cartons ; averti, on ne change pas de jeu. **L15-11** 45 m pour un ballon dans la surface. **L15-12** à dix, pas de réorganisation.

1. **Lois du jeu de l'IFAB** (accès libre) : Lois 11, 12, 13, 14, 17. Confirme ou corrige L15-1 et L15-10. **La plus urgente.**
2. **Gardien** : part des arrêts captés, repoussés, déviés en corner ; où va le ballon (L15-4).
3. **Origine des corners** : arrêt, tir contré, centre contré, dégagement ; direction d'un tir contré.
4. **Corner** : attaquants et défenseurs dans la surface, zone contre individuel, part des corners courts (L15-5, L15-6).
5. **Tête au but en match** : vitesse, précision (L15-7).
6. **Hors-jeu** : qui se trompe, de combien ; montée volontaire de la ligne.
7. **Fautes** : part donnant un jaune, par type ; penaltys par match ; part des fautes de dos.
8. **Mur** : nombre selon distance et angle ; vitesse et effet d'un coup franc direct (L15-8, L15-9).

## À VALIDER PAR RAPHAËL

A. **Le gardien repousse un ballon qu'il atteint tout juste (R204)**, sans source chiffrée. *Proposition* : oui ; sans elle il n'y a presque pas de corner, et 58 arrêts captés sur 58 est faux à coup sûr. *Autre choix* : attendre la question 2.
B. **La tête au but avec une vitesse provisoire de 15 m/s (R206)**. *Proposition* : oui, marquée provisoire, remplacée dès que la Recherche répond. *Autre choix* : la garder éteinte ; un corner ne donnerait alors aucun but de la tête.
C. **Les cartons sans hasard, selon la nature de la faute (R210)**. *Proposition* : oui ; critères corrigés dès que les Lois sont lues.
D. **À dix, personne ne prend la place vide (R211)**. *Proposition* : oui, jusqu'aux remplacements ; c'est à toi de réorganiser, pas au moteur.
