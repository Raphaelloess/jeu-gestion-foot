# Lot de corrections du diagnostic : tireur, fermeture du porteur libre, sortie gardée, gardien (R158 à R163)

SOURCE : diagnostic du 2026-12-21 (`memoire/seances/2026-12-21-diagnostic-fin-moteur/qualite-realisme.md`, causes 1 à 4) ; `recherche/tactique/10-tir-et-gardien.md` (§1 : loi vitesse-précision, « les tirs rapides au sol montent souvent à plus de 50 cm », « le centre de la dispersion se déplace avec la vitesse » ; §2 : départ du gardien 0,22 s avant le contact, prévisibilité du tireur, « fermer l'angle », pas de « no man's land ») ; `recherche/tactique/05-jeu-de-tete-tacle-compensation.md` (T1 « le dernier défenseur doit engager », T2, point 3 « recule si le porteur a du temps ») ; `recherche/tactique/08-comportements-defense-attaque.md` (sujet 4 : A9, « sortir avec l'intention de revenir », « l'hésitation entre les deux laisse l'attaquant recevoir » ; sujet 6 : A21, environ 65 % des tirs sous pression) ; `recherche/tactique/09-principes-de-raphael-defense.md` (principe individuel 1 « cadrer sans se jeter », principe collectif 3 « le mieux placé intervient ») ; chapitre 7 du doc (« Décision du porteur » : probabilité de réussite estimée ; « Gardien » : arc devant son but, réflexes ; « Pressing » : quelques secondes) ; Lois du jeu, loi 1 (surface de but : 5,5 m). Règles voisines : `05-chantier-2-tir-et-gardien.md` (R131 à R139), `07-chantier-4-defense-collective.md` (R151, R152, R157), `04-chantier-1-pressing-sur-la-passe.md` (R128, R129), `03-…lot-2…` (R119, R123), `01-etapes-1-2.md` (R75, R98, R115).

CE QUE LE JOUEUR CHERCHE À FAIRE : que ses tireurs visent un côté sans connaître le gardien d'en face, et que les frappes fortes montent ou partent au-dessus ; que sa défense ne laisse pas un porteur libre arriver seul à 8 m, sans que deux centraux se renvoient la sortie ; que son gardien lise le tireur et se place pour fermer l'angle.

Écrit le 2026-12-21 par `design-tactique`. Spécification seulement, rien n'est codé. **Aucun chiffre n'est visé** : les 110 buts par match, les 82 % de cadrés et les 6,8 % d'arrêts du diagnostic sont des signaux qui ont servi à trouver les défauts, jamais des cibles ni des conditions d'arrêt.

**État au 2026-12-21, après le code et la mesure : R161 est sortie du groupe du lot.** Codée à la lettre, elle ne tient pas son critère de fin (section 7 : « sur E3, les allers-retours et les désignations par match ne montent pas par rapport à E2 ») : sur le lot différencié de 20 graines, les allers-retours passent de 72,4 à 1043,5 par match et les changements de désigné de 735,2 à 1692,5. **Cause, nommée par le compteur (a) : 1086,1 changements par match remplacent un désigné dépassé par un autre joueur lui-même dépassé** (point 4 de la règle : « cas (i) à (iii), le choix de R115, D exclu » ; quand tous les candidats sont derrière le porteur, ce choix est un autre dépassé, relevé à son tour au pas suivant par le cas (ii), et ainsi de suite). **La règle est à récrire** (par `design-tactique` et `design-technique`) ; rien n'a été réglé pour faire baisser ce nombre. En attendant : son code est gardé tel quel, elle reste éteinte par défaut, l'option `--avec-corrections-du-diagnostic` ne l'allume plus, et elle a sa propre option, `--avec-sortie-gardee` (refusée sans `--avec-corrections-du-diagnostic`), pour la remesurer. Sans elle, les cinq autres règles tiennent le critère : allers-retours 72,9 par match (72,4 sur E2), changements de désigné 558,4 (735,2 sur E2). Les passages touchés ci-dessous portent la mention « (hors groupe) ».

## En bref, pour Raphaël

| Ce que le diagnostic a vu | Règle | En une phrase |
|---|---|---|
| Le tireur connaît au centimètre la portée du gardien et vise juste au-delà | **R158** | Le tireur voit où est le gardien et sa taille, mais pas ses réflexes : il juge sur une portée « entre le plus lent et le plus vif ». |
| 0 tir à mi-hauteur ou haut sur 2 987 : une frappe rasante reste rasante | **R159** | Plus on frappe fort, plus le ballon monte au-dessus du point visé (mesuré sur penalty). |
| Un porteur libre fait 25 m sans défenseur à moins de 8 m ; la ligne recule aussi vite qu'il avance | **R160** | Quand la ligne ne peut plus reculer (bord de la surface), le premier défenseur qui peut se placer entre lui et le but sort et le cadre ; la ligne tient au bord de la surface. |
| Deux centraux voisins se rendent la sortie toutes les 5 à 10 pas | **R161** (hors groupe : critère non tenu, à récrire) | Celui qui est sorti garde la sortie, sauf s'il est dépassé, trop loin de sa ligne, ou si un partenaire arrive nettement plus tôt. |
| Le gardien ne bouge qu'après le départ du ballon | **R162** | Il lit le geste du tireur et part 0,22 s avant la frappe, du bon côté le plus souvent, parfois du mauvais. |
| Le gardien est toujours à 2 m de sa ligne au tir | **R163** | Il s'avance jusqu'à ce que son plongeon couvre l'angle du tireur, sans quitter sa surface de but. |
| « Gardien faible 80 » n'est pas lu (`reflexes` absent des fichiers) | **D1** (données) | Les gardiens du scénario différencié reçoivent leurs réflexes (40 et 80). |

Six interrupteurs, éteints par défaut. Une option de match, `--avec-corrections-du-diagnostic`, allume ensemble R158, R159, R160, R162 et R163 ; R161 a son option à part, `--avec-sortie-gardee` (voir « État au 2026-12-21 » ci-dessus).

## 0. Ce que le lot change, et ce qu'il ne change pas

Le diagnostic classe quatre causes. Ce lot en traite chaque partie qui est un **comportement faux** ; il ne règle aucune valeur pour faire baisser un chiffre.

- **Cause 1 (le tireur).** Viser le coin bas est un vrai comportement (fiche 10, T5) : R158 ne l'interdit pas. Ce qui est faux, c'est la connaissance exacte du gardien (le porteur appelle `Arrete` avec les vrais réflexes) et l'absence de ballon qui monte. Un tir à 8 m dans le coin reste souvent le meilleur choix : ce qui change son issue, c'est le défenseur qui ferme (R160, pression dans E), le gardien qui part avant (R162) et le ballon qui monte vers ses mains (R159).
- **Cause 2 (personne ne ferme).** Lu dans le code : face à un porteur libre, R151 tient la ligne à 8 m devant lui (`ligne.ecart_recul` 8 m = `defense.rayon_sortie` au cran 3) ; un central en face est écarté par R119 (son voisin, à 14 m, ne couvre pas à temps) ou par R123 (son point de rencontre est 6 m au-dessus d'une ligne qui a reculé de 8 m) ; aucun n'est de rang 1 tant qu'il recule à la même vitesse. R160 ajoute la sortie qui manque ; R161 (point 1) retire le conflit R151–R123.
- **Cause 3 (le gardien).** Le diagnostic montre que la position du gardien n'est pas le levier des arrêts (2 → 5 m : 8,9 → 8,7 %). R162 et R163 reproduisent deux comportements réels absents, **sans attendre d'effet chiffré**.
- **Cause 4 (allers-retours).** La cause exacte n'a pas pu être isolée. R161 corrige le comportement (on garde la sortie) et un compteur nouveau (section 5, a) dit, avant tout réglage, quelle cause provoque chaque changement.

**Hors lot** : penalty, lob et gravité du tir, descente de la ligne dans la surface avec le ballon (R99), orientation du corps du tireur, relâchement du ballon par le gardien, réputation du gardien (connaissance par le recrutement). Voir section 11.

## 1. Comportements réels reproduits

| N° | Comportement réel | Source, fiabilité | Règle |
|---|---|---|---|
| X1 | Un tireur ne vise pas un point fixe avec une précision connue : il choisit selon le gardien qu'il voit ; il ne connaît pas ce que le gardien peut atteindre. | Fiche 10 §1 (« ne vise pas un point à 1 m avec 4° quel que soit le contexte ») ; chapitre 7 (« probabilité de réussite » estimée par le porteur) ; diagnostic, cause 1 : **moyenne**, aucune mesure de ce que sait le tireur | R158 |
| X2 | Le centre de la dispersion se déplace avec la vitesse ; les tirs rapides visés au sol montent souvent à plus de 50 cm. | J. Biomech. 72, 2018 (fiche 10 §1) : **M**, qualitatif | R159 |
| X3 | Le défenseur retarde quand le porteur a du temps, mais le dernier défenseur doit engager ; la ligne recule d'un seul tenant ; environ 65 % des tirs sont pris sous pression. | Fiche 05 (T1, point 3) ; fiche 04 (G5) ; fiche 08 (A21, définition du fournisseur) ; principe individuel 1 de Raphaël : **moyenne**, aucune distance | R160 |
| X4 | Le central sort « avec l'intention de revenir » et tient sa place sinon ; l'hésitation entre sortir et tenir laisse l'attaquant recevoir ; le mieux placé intervient ; le pressing dure « quelques secondes ». | Fiche 08, sujet 4 (A9) ; principe collectif 3 ; chapitre 7 (« Pressing ») : **moyenne** | R161 |
| X5 | Sur penalty, le gardien part environ 0,22 s avant le contact ; le côté du tireur se lit à 55-64 % 0,4 s avant l'impact, à 80-90 % à l'impact ; la direction est engagée environ 115 ms avant le contact. | Frontiers 2018, 330 penaltys (fiche 10 §2) : **M** sur penalty ; Higueras-Herbada 2020 : **f** ; hors penalty : **sans source** | R162 |
| X6 | Le gardien se place sur un arc et ferme l'angle ; il défend le but ou l'espace, jamais entre les deux. | Fiche 10 §2 (G5, G7 : FIFA, UEFA) : **M, qualitatif**, aucun chiffre de position | R163 |

**Lectures tranchées sur source** (pas renvoyées à Raphaël) :
- « Cadrer sans se jeter » est le **principe individuel 1** de la fiche 09 (la consigne le nomme « principe 4 » : c'est le même texte). Il se lit comme : le défenseur qui ferme vise le point côté but (K), pas le ballon, et ne tacle que si R80 le juge favorable.
- « Un autre nettement mieux placé » (consigne) se lit sur la mesure de R115 : il arrive au point côté but au moins une demi-seconde plus tôt (`designation.marge_relais`). Une différence plus petite que la période de décision est du bruit (A9 : l'hésitation coûte).
- La profondeur de sortie de R123 se mesure depuis la ligne **tenue** (u_M), pas depuis la ligne qui recule devant un porteur libre (u_M' de R151). Sinon, la sortie qui arrêterait le recul est interdite par ce recul même. Cela tranche le point P2 de la relecture du chantier 4 pour R123 ; R119 garde u_M' (la couverture se prend où la ligne est vraiment).

## 2. Les règles

**Notations.** Celles des chantiers 2 et 4. Repère du tireur (u ; v) pour R158, R159, R162 ; repère de l'équipe qui défend (u vers son but, G = (0 ; 0)) pour R160, R161, R163. n(x) = attribut / 100. « Mesure de R115 » : k_J (t_J = k_J × 0,1 s), course d_J, point M_J, sur K(t) (K_a(t) si R120 est allumée). « Dépassé » : u_J > u_P + `compensation.marge` (définition de R106). Les angles sont en degrés.

R158. **Le tireur ne connaît pas la portée exacte du gardien (Décision seulement).** Allumée (sans effet sans R133 et R135), partout où la Décision calcule la chance d'un tir (note du tir R133, choix R134, p0 de R113, Qtir de R140 à R148, Π de R156, `TirerDeLoin`), le test d'arrêt d'un nœud de la grille est remplacé par un **arrêt estimé** A_est entre 0 et 1 :
1. **Ce qu'il voit** (photo) : la position du gardien, son plan, sa taille, son motif (posture basse) ; donc Δ, t_g, r0, r_p, h_c de R135, inchangés. Tireur dans le plan ou derrière, ou trajectoire parallèle : A_est = 0 (R135, 1).
2. **Ce qu'il ne voit pas** : ses réflexes. C_0 = la couverture de R135, 4 calculée avec n(reflexes) = 0 (t_r = 0,144 s, v_p = 3 m/s) ; C_1 avec n(reflexes) = 1 (t_r = 0,055 s, v_p = 4 m/s). τ_p de chacun avec son v_p.
3. **A_est** = 1 si Δ ≤ C_0 ; 0 si Δ > C_1 ; sinon (C_1 − Δ) / (C_1 − C_0). C'est la part des gardiens possibles (réflexes de 0 à 100, la couverture prise linéaire entre les deux bouts) qui arrêteraient ce ballon.
4. Avec R162 allumée : A_est = q̄ × A_est(bon côté) + (1 − q̄) × A_est(mauvais côté), chaque branche avec son τ de R162, 3, et q̄ = q à anticipation 50 (il ne connaît pas non plus l'anticipation du gardien).
5. **Somme entière** : a = plancher(100 000 × A_est + 0,5) (entier de 0 à 100 000) ; le terme d'un nœud est w_i × w_j × (100 000 − a) si le nœud est cadré et non contré, sinon 0 ; la somme se fait en entier long (au plus 10^15) ; p = somme / 10^15, puis bornerP. La borne haute de la réduction (d) (somme sans contre) reste une borne haute. Règle éteinte et R162 éteinte : sommes et échelle d'aujourd'hui (10^10), au bit près.
6. **La Physique ne change pas** : l'arrêt du tir joué reste R135 (et R162) avec les vrais attributs. R133, 5 (« ce qui sépare le porteur de la Physique ») gagne une ligne : le porteur ne connaît ni les réflexes ni l'anticipation du gardien.
7. Le test exact de la fonction unique (S83, 196 nœuds) porte sur la version **exacte** de la fonction (vrais attributs), que la Physique emploie ; la version estimée est une seconde lecture de la même grille et des mêmes trajectoires.
- *Comportement réel* : X1. **Sans source** : CD-1 (ignorance complète des réflexes, de 0 à 100 à parts égales), CD-2 (couverture linéaire entre C_0 et C_1).

R159. **La frappe forte monte.** Allumée (sans effet sans R131), dans `Trajectoire` (une seule fonction, Décision et Physique), l'écart d'élévation devient :

  **écart = z2 × σ_v × E + b(v)**, avec **b(v) = `tir.montee_ref` × (v / `tir.vitesse_ref`)^`tir.exposant_v`** (degrés)

1. b ne dépend ni de la surface (T), ni du pied (F), ni de E : c'est un déplacement du centre, pas une dispersion. Le point visé ne change pas : le tireur ne compense pas (les joueurs expérimentés de l'étude ne compensent pas). Comme il connaît sa dispersion (C2-12), la chance estimée le compte : la hauteur « haut » à pleine vitesse perd de sa valeur, et R134 peut préférer une hauteur ou une force plus basse.
2. Éteinte : l'écart reste z2 × σ_v × E, **sans addition d'un zéro** (un « + 0,0 » peut changer un zéro négatif et l'empreinte).
3. Aucun tirage de plus. La ligne `tir` du journal ne change pas : `franchit` montre la hauteur.
- *Comportement réel* : X2. **Sans source** : CD-3 (« souvent » lu comme la médiane : un tir visé au sol à 30 m/s passe la ligne à 0,50 m à 11 m, d'où 0,91° à 18 m/s), CD-4 (même exposant que σ_v ; indépendant de T, F et E). **Lien avec C2-2** : `tir.sigma_v_ref` a été calculé sans ce déplacement ; les deux se recalculent ensemble en 2.6 sur les tableaux 3 et 4 de l'étude (question Recherche i).

R160. **Le porteur libre est fermé avant la surface.** Allumée. Équipe E sans ballon, porteur adverse P (joueur de champ, ballon `tenu`), en jeu, hors mise en place. **Condition** : P est libre (R151 : aucun joueur de champ de E à `pression.rayon` ou moins) **et** u_P ≤ 16,5 + `ligne.ecart_recul` (24,5 m aujourd'hui : là où la ligne de R151 atteint son plancher et ne peut plus reculer).
1. **Rang 3 de R115.** Quand la condition est vraie et que les rangs 1 et 2 sont vides (après R119 et R123), le choix se fait parmi les joueurs de champ de E qui peuvent être désignés (R75 : ni éliminé, ni envoyé au ballon, ni en anticipation) et **non dépassés**, **sans rayon de sortie, sans R119 ni R123**, sur la mesure de R115. Le plus petit k ; à égalité : le désigné en place, puis la plus courte course, puis le plus petit numéro. Un candidat dont la mesure n'aboutit jamais n'est pas retenu.
2. **Cas (f) de désignation.** À un pas où la condition est vraie et où aucun défenseur de E n'est désigné sur P, une désignation est faite (rang 1, 2, sinon 3). Ordre des cas : (a), (b), (c), **(f)**, (e), (d) ; toujours une seule désignation par équipe et par pas. Si personne n'est trouvé, rien n'est annoncé et le compte de `defense.periode` ne repart pas (comme R126, 2).
3. **Option et cible : sans se jeter.** Comme tout désigné : en zone de danger, R98 (« cadrer », point K à `defense.distance_cadrage`) et R152 (point à `tacle.distance` s'il est couvert ou dernier) ; hors zone, R76 avec R120 et R124 (approche freinée). Sa cible n'est jamais le ballon. Le tacle reste R80 avec son seuil (« retarder si le tacle n'est pas favorable »).
4. **La ligne tient au bord de la surface.** Quand P est **pressé** et 16,5 < u_P ≤ 16,5 + `ligne.ecart_recul`, R151 donne u_M' = min(u_M ; 16,5) au lieu de min(u_M ; max(u_P ; 16,5)) (lecture P4). La ligne ne remonte pas au niveau du porteur au moment où un partenaire le ferme. Ailleurs, R151 ne change pas.
- La règle ne touche pas R99 (la ligne qui descend avec un ballon déjà sous elle dans la surface).
- *Comportement réel* : X3. **Sans source** : CD-5 (le seuil lié au plancher de R151), CD-6 (rang 3 sans rayon ni filtres : « le dernier doit engager », étendu à « quelqu'un doit sortir »), CD-7 (la ligne tient à 16,5 pendant la fermeture).
- **Renvoi (2026-12-22)** : R199 (`14-lot-fermer-le-tireur.md`) applique le même choix dès la frappe d'une passe, au lieu d'attendre la réception.

R161. **Le sortant garde la sortie (retouche de R119, R123, R128 et des cas (d) et (e) de R115).** Allumée. **(Hors groupe depuis le 2026-12-21 : critère non tenu, règle à récrire. Le défaut est au point 4 : un désigné dépassé y est remplacé par « le choix de R115, D exclu », qui est un autre dépassé quand tous les candidats sont derrière le porteur ; 1086,1 remplacements dépassé → dépassé par match. Le texte ci-dessous est celui qui a été codé, inchangé.)**
1. **u_L de R123** = u_M, la hauteur tenue par le meneur (après R77, avec B\* de R150 si allumée), **avant** R151. Pour tous les candidats. R119 garde u_M' de R151 (lecture P2 du chantier 4).
2. **Le désigné en place D sur le même porteur P**, à une désignation de période (d) et au test du cas (e) relu, **reste désigné**, sauf dans un de ces quatre cas :
   - (i) D ne peut plus être désigné (cas (c)) ;
   - (ii) D est **dépassé** (u_D > u_P + `compensation.marge`) ;
   - (iii) D, membre de la ligne, hors zone, est écarté par **R123** (avec u_L du point 1) : « l'intention de revenir » ;
   - (iv) un autre candidat J **de rang 1** (rayon nu), retenu par R119 et R123, arrive **nettement plus tôt** : k_J + `designation.marge_relais` ≤ k_D (k_D infini si D n'atteint jamais son point).
3. Le rang de D (R115, avec la marge de R129) et R119 ne sont plus lus pour lui. Hors des cas (i) à (iv) : à la période, il est redésigné comme aujourd'hui (le compte repart, R76 refait l'option, R127 garde le drapeau) ; au cas (e), aucune désignation.
4. **Remplacement** : cas (i) à (iii), le choix de R115 (avec rang 3 de R160 si allumée), D exclu ; cas (iv), le J qui remplit (iv) au plus petit k, puis la plus courte course, puis le plus petit numéro.
5. R126 (en vol) ne change pas.
- *Comportement réel* : X4. **Sans source** : CD-8 (`marge_relais` = une période), CD-9 (u_M pour R123).

R162. **Le gardien lit le geste du tireur et part avant la frappe.** Allumée (sans effet sans R135). Pour un tir cadré non contré, gardien qui décide :
1. **Le côté** : s = signe(v_b − v_G) dans son plan (R135, 2). Si |v_b − v_G| ≤ r0, le ballon vient sur lui : R135 tel quel.
2. **La lecture** : la Physique tire au pas de la frappe, **juste après z1 et z2**, sur le flux `physique`, un nombre x uniforme sur [0 ; 1). Ce tirage est fait **pour chaque geste TIRER** dès que la règle est allumée (cadré ou non, contré ou non, gardien présent ou non) : le flux ne dépend pas de l'issue. Bon côté si x < q, avec q = `gardien.lecture_lente` + n(anticipation) × (`gardien.lecture_vive` − `gardien.lecture_lente`) ; `anticipation` est l'attribut du gardien lu dans son fichier.
3. **Ce qu'il couvre** (R135, 4, avec ce τ) : bon côté, τ = t_g + `gardien.depart_anticipe` (il est déjà parti, aucune réaction à retrancher) ; mauvais côté, τ = t_g − t_r − `gardien.depart_anticipe` (il doit s'arrêter et repartir). τ ≤ 0 : C = r0. Δ et h_c ne changent pas. Arrêt si Δ ≤ C, comme R135, 6.
4. **Journal** (règle allumée seulement) : champ `lecture` (« bon » ou « mauvais ») sur la ligne `tir` quand le point 1 l'a utilisé ; absent sinon.
5. **Chance exacte** (R133) : le nœud vaut q × B(bon) + (1 − q) × B(mauvais), en entier comme R158, 5. Chance estimée : R158, 4.
- *Comportement réel* : X5. **Sans source** : CD-10 (le départ anticipé hors penalty), CD-11 (q interpolé à 0,22 s sur des observateurs), CD-12 (le mauvais côté coûte t_r + 0,22 s), CD-13 (l'attribut `anticipation` comme lecture).
- **Renvoi (2026-12-22)** : R186 (`12-lot-gardien-soutien-visee.md`), allumée, remplace R162 en jeu ouvert (le gardien réagit au ballon, comme R135) ; R162 et ses trois valeurs restent réservées au penalty.

R163. **Le gardien ferme l'angle selon la distance.** Allumée (sans effet sans R157), l'avancée a de R136 et R137 devient, pour un ballon B lu par R66, I et |B − I| de R157, n_g et n_d ses distances aux poteaux :
1. tan(α/2) = 7,32 × u_B / (n_g × n_d + u_B² + v_B² − 3,66²) (le demi-angle sous lequel le tireur voit le but ; u_B ≤ 0 : point 4).
2. x\* = r_p / tan(α/2), r_p de R135, 5 (sa taille) : la distance au ballon où son plongeon couvre la moitié du but vue du tireur.
3. a = max( a_R137(d) ; borner(|B − I| − x\* ; `gardien.avancee_tir` ; `gardien.avancee_max_tir`) ). Ballon dans l'axe : a = 0,478 × d entre 4,18 et 11,50 m (taille 180).
4. u_B ≤ 0 : a = a_R137(d). La cible est celle de R157 avec ce a (min(a ; |B − I|), v borné à ±3,66, surface).
5. R138 (fermer, sortir) ne change pas ; un attaquant à 3 m ou moins le fait fermer.
- Ce qu'on voit : ballon entre 11,5 et 35 m dans l'axe, gardien à 5,5 m (au lieu de 2) ; l'attaquant approche, il recule pour garder l'angle couvert ; à 5,75 m, l'attaquant est à 3 m de lui et il ferme.
- *Comportement réel* : X6. **Sans source** : CD-14 (le plongeon couvre la demi-largeur vue du ballon), CD-15 (borne à 5,5 m : la surface de but, la frontière « défendre le but / défendre l'espace » ; le lob n'existe pas dans le moteur, aller plus loin serait gratuit), CD-16 (le temps de vol n'entre pas dans le placement).
- **Renvoi (2026-12-22)** : R194 (`13-lot-gardien-au-tir.md`), allumée, fait de cette avancée un plafond (il s'avance moins si le porteur peut servir un partenaire) ; R193 fait lire au gardien le point d'arrivée d'une passe.

D1. **Données (sans interrupteur, ce n'est pas une règle).** `equipe-forte.json` : gardien 1, `"reflexes": 40` ; `equipe-faible.json` : gardien 1, `"reflexes": 80` (la valeur de leurs autres attributs). Les équipes d'essai `equipe-a` et `equipe-b` ne changent pas : les empreintes des graines 42 et 18 non plus. Le lot différencié avec R135 allumée change : sa mesure de référence se relève à nouveau (section 7).

**Ordre dans le code.** R158 et R162, 5 : `ModeleDuTir` (lecture estimée et exacte) ; R159 : `ModeleDuTir.Trajectoire` ; R162, 1 à 4 : la Physique du tir (`TirEtGardien.cs`, `tech-moteur-physique`) ; R160, 1 et 2, et R161, 2 à 4 : `SortirSurLePorteur.cs` (`ChoixDeR115`, `PeriodeDeR115`, `CasERelu`, l'ordre de `Designer`) ; R160, 4 : `DefenseCollective.UQuiRecule` ; R161, 1 : `SortirOuTenir.UDeLaLigne` (R123 seulement) ; R163 : `LeGardienSePlace.AvanceeDuGardien`, qui reçoit la position du ballon. Décision : `tech-moteur-ia`.

## 3. Données

| Nom dans `agents.json` | Valeur | Unité | Justification de la valeur de départ | Contrôle |
|---|---|---|---|---|
| `tir.montee_ref` | 0,91 | ° | « Souvent » au-dessus de 50 cm (M) lu comme la médiane : à 30 m/s, 0,50 m à 11 m, soit 2,60° ; ramené à 18 m/s par (18/30)^2,06 (SS, CD-3) | ≥ 0 ; 0 = R159 sans effet |
| `gardien.depart_anticipe` | 0,22 | s | Départ moyen avant le contact, 330 penaltys (M) ; hors penalty SS (CD-10) | ≥ 0 |
| `gardien.lecture_lente` | 0,66 | — | Prévisibilité interpolée à 0,22 s avant le contact, bas des fourchettes : 0,55 + 0,25 × 0,45 (calcul de la fiche sur M ; SS, CD-11) | 0,5 à 1 |
| `gardien.lecture_vive` | 0,76 | — | Même calcul, haut des fourchettes : 0,64 + 0,26 × 0,45 (SS, CD-11) | ≥ lente, ≤ 1 |
| `gardien.avancee_max_tir` | 5,5 | m | Profondeur de la surface de but (loi 1, F) ; la lire comme limite du « défendre le but » est SS (CD-15) | ≥ `avancee_tir` |
| `designation.marge_relais` | 5 | pas | Une période de décision (`decision.periode`) : un relais qui gagne moins qu'une période est du bruit (SS, CD-8) | ≥ 0 ; 0 = le plus tôt arrivé reprend |

Valeurs réemployées : `ligne.ecart_recul`, `pression.rayon`, `compensation.marge`, `defense.distance_cadrage`, `tacle.distance`, `tir.vitesse_ref`, `tir.exposant_v`, `gardien.*` de R135, `gardien.avancee_tir`. Constantes du terrain : 16,5 m, 3,66 m. **Aucun réglage tactique nouveau.** Tout est caché au joueur.

Avec taille 180 et anticipation 50 : q = 0,71. Réflexes 0 : t_r 0,144 s, v_p 3 m/s, τ_p 0,337 s ; réflexes 100 : 0,055 s, 4 m/s, 0,2525 s (r0 0,90 m, r_p 1,91 m). b(v) : 0,91° à 18 m/s, 1,51° à 23 m/s, 2,61° à 30 m/s.

**Interrupteurs** (un par règle, éteints par défaut, clés `regles_allumees`) :

| Règle | Propriété | Clé | Éteinte | Exige |
|---|---|---|---|---|
| R158 | `AvecPorteeEstimee` | `portee_du_gardien_estimee` | Le porteur lit `Arrete` exact | R133, R135 |
| R159 | `AvecFrappeQuiMonte` | `frappe_qui_monte` | Écart z2 × σ_v × E | R131 |
| R160 | `AvecFermetureDuPorteurLibre` | `fermeture_du_porteur_libre` | Rangs 1 et 2, pas de cas (f), P4 | point 4 : R151 |
| R161 (hors groupe) | `AvecSortieGardee` | `sortie_gardee` | Période et (e) de R115, R128, R129 ; R123 sur u_M' | — |
| R162 | `AvecGardienQuiAnticipe` | `gardien_qui_anticipe` | R135 tel quel, aucun tirage | R135 |
| R163 | `AvecGardienQuiFermeLAngle` | `gardien_ferme_l_angle` | a de R136-R137 | R157 |

« Exige » : sans la règle exigée, aucune différence (pas de refus).

**Option de match** `--avec-corrections-du-diagnostic` : R158, R159, R160, R162 et R163 (les six jusqu'à la mesure du 2026-12-21 ; R161 en est sortie, critère non tenu). **Option à part** `--avec-sortie-gardee` : R161 seule, en plus ; refusée sans `--avec-corrections-du-diagnostic`, avec un message qui dit pourquoi elle est à part et donne la commande entière. `--avec-corrections-du-diagnostic` est refusée sans `--avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective`, avec un message qui donne la commande entière à écrire. `./simu rejouer` et `./simu lot --differencie` acceptent la même option, et un test le vérifie (règle du 20/12 : un outil de jugement doit voir ce qu'il juge).

## 4. Ce que le joueur voit

Rien de nouveau dans l'éditeur, aucune vérité affichée, aucune estimation signée par le staff. `effort_pressing` règle toujours jusqu'où ses joueurs vont **loin de la surface** ; près d'elle, même au cran 1, quelqu'un ferme un porteur libre (texte d'aide du curseur à compléter, R160 allumée seulement). En visionneuse : le ballon frappé fort qui monte, le défenseur qui sort sur le porteur au bord de la surface pendant que la ligne tient, le gardien qui part avant la frappe (parfois du mauvais côté), et qui se tient à 5,5 m face à un tireur lointain.

## 5. Compteurs (des signaux, jamais des cibles)

Hors journal, sous « Corrections du diagnostic (R158 à R163) ». **Le compteur (a) se code en premier** et se relève sur E2 avant d'allumer quoi que ce soit : il dit si la cause supposée de la cause 4 est la bonne.
- (a) **Changements du désigné en place sur le même porteur**, par cause : (c) ; dépassé ; R123 ; nettement mieux placé ; et, R161 éteinte, rang perdu (période), R119, cas (e). Plus : bascules de u_L de R123 d'un pas au suivant (porteur libre ↔ pressé), allers-retours (compteur (f) de R115), changements entre deux membres voisins de la ligne en 10 pas ou moins.
- (b) **Porteur libre près de la surface** : pas où la condition de R160 est vraie ; désignations de rang 3 ; u_P au premier pas où le porteur cesse d'être libre ; distance du défenseur le plus proche au tir (répartition), part à 2 m ou moins.
- (c) **Tir** : hauteur au franchissement par bande (bas < 0,8 m, mi, haut > 1,6 m) pour tous les cadrés ; non cadrés au-dessus ; hauteurs visées choisies ; écart moyen entre p estimé et p exact par bande de distance.
- (d) **Gardien** : lectures bonnes et mauvaises, arrêts dans chaque branche ; avancée au pas de chaque tir (répartition).

## 6. Validation : situations S103 à S109

Repères : S103, S104 et S107 dans celui du chantier 2 (A attaque vers u = 105, B1 garde ce but, positions en (u ; v), au journal y = −v) ; S105 et S106 dans celui du lot 2 (A défend le but en u = 0) ; S108 dans celui du but gardé (u depuis la ligne de but). Attributs 50, taille 180, crans 3, sauf mention. **Le programme `calculs/corrections_du_diagnostic.py` (à écrire par `design-technique`, lancé par le CEO) fait foi** ; il réutilise `tir_et_gardien.py`, `defense_collective.py` et `course.py`. Si une scène ne montre pas ce qu'elle annonce, on change la scène, jamais le constat.

**S103 « il ne connaît pas le gardien » (R158 ; R131 à R135 allumées).** La scène S83 (A10 en (89 ; 0), B1 en (103 ; 0), tir exact au pas 1, visée choisie). Coin bas droit, nœud central, Δ = 2,9403 m :
- 13,8 m/s (t_g 1,0341 s) : C_0 = 3,570 ≥ Δ : A_est = 1 (arrêté, comme sans la règle).
- 18,4 m/s (t_g 0,7756 s) : C_0 = 2,795, C_1 = 3,314 : **A_est = 0,72** ; sans la règle, C = 3,072 ≥ Δ : arrêté à coup sûr. Le p estimé de ce candidat est **strictement plus grand** que 0,1499.
- 23 m/s (t_g 0,6204 s) : C_1 = 2,849 < Δ : A_est = 0 (but, comme sans la règle).
- **`reflexes-20` et `reflexes-80`** : avec R158, `p_estime` est **le même** au millième dans les deux (0,458 et 0,287 sans la règle) ; le point visé aussi. La Physique, elle, voit les vrais réflexes : à nœud imposé, l'issue est celle de S83 `reflexes-20` / `reflexes-80`.
- Le programme donne le p de chaque candidat et le choix ; aucun choix n'est imposé ici.

**S104 « la frappe forte monte » (R159 ; R131 allumée).** A10 en (94 ; 0), TIRER forcé vers (v = +3,16 ; h = 0), parcours au sol 11,445 m, z1 = 0, gardien figé hors du but.
- z2 = 0 : à 23 m/s, b = 1,508°, le ballon passe la ligne à **0,30 m** ; à 18 m/s, b = 0,91°, à **0,18 m**. `sans-regle` : 0,00 m aux deux vitesses.
- z2 = +1 à 23 m/s (σ_v 1,42°) : **0,59 m** (0,28 m sans la règle).
- `haut` : visée h = 1,94, 23 m/s, z2 = +1 : élévation 9,621° + 1,421° + 1,508° : **2,55 m, au-dessus de la barre** ; `haut-sans-regle` : 2,23 m, cadré.

**S105 « le porteur libre est fermé avant la surface » (R160 ; l'autre bouge).** Chantiers 1 à 4 allumés. B9 déplacé de (40 ; 2) à (14 ; 2) à 5 m/s (0,5 m par pas, `du_pas` 1, `au_pas` 53) ; photo du pas k : u = 40 − 0,5 × (k − 1). Ligne A2 à A5 libres, postes (30 ; 20), (30 ; 7), (30 ; −7), (30 ; −20), meneur A3. Milieux A6 à A9 figés en u = 60. `effort_pressing` au cran 1 (rayon 4 m). Gardien A1 figé en (1 ; 0). Durée 60.
- Photo du pas 32 : B9 en u = 24,5, la condition devient vraie (B9 libre : A3 est à plus de 5 m de lui). Rangs 1 et 2 vides (cran 1). **Rang 3 : A3 désigné** (5 m de côté contre 9 m pour A4), motif `cadrage` ou `engagement`.
- **Constat** : B9 cesse d'être libre (un défenseur à 4 m ou moins) **avant** la photo du pas 48 (u = 16,5) ; à cette photo, la cible u des membres de la ligne sans rôle est **16,5** (R160, 4), pas u_P.
- `sans-regle` : le programme donne le premier pas où B9 n'est plus libre (constat attendu : plus tard qu'avec la règle, ou jamais avant le tir de la scène) et la cible de la ligne à cet instant.
- `cran-5` : même scène, cran 5 (rayon 12 m) : un défenseur est désigné par le rang 1 avant le pas 32 ; R160 ne change rien (contrôle que le rang 3 ne joue que si les rangs 1 et 2 sont vides).

**S106 « le sortant garde la sortie » (R161 ; l'autre bouge).** Chantiers 1 à 4 allumés, hors zone. B9 déplacé de (50 ; 0) à (32 ; 0) à 3 m/s (0,3 m par pas, `du_pas` 1, `au_pas` 61). Ligne A2 à A5 libres, postes (30 ; 20), (30 ; 4), (30 ; −4), (30 ; −20), meneur A3. Milieux figés en u = 60. Gardien figé. Durée 70.
- **Constat avec R161** : de sa première désignation à la fin, le même défenseur reste désigné sur B9, ou chaque changement porte une cause (i) à (iv) au compteur (a) ; aucun aller-retour A3 → A4 → A3.
- `sans-regle` : le programme donne le désigné pas par pas et la cause de chaque changement. Si la scène ne montre aucun échange entre A3 et A4, elle est remplacée par l'extrait du match du diagnostic (graine 7, lot différencié, autour du pas 1 125), rejoué en situation.
- **`il-file`** (cas (iv)) : B9 déplacé de (36 ; 0) à (36 ; −14) à 5 m/s (0,5 m par pas, `au_pas` 29) ; A3 libre en (34 ; 0), A4 libre en (30 ; −10). A3 est désigné au départ ; quand B9 file vers A4, A4 arrive au moins 5 pas plus tôt : **un seul changement A3 → A4**, cause « nettement mieux placé », aucun retour.
- **Tests unitaires** (photo construite) : D au contact, non dépassé, un J de rang 1 avec k_J = k_D − 4 : D gardé ; avec k_J = k_D − 5 : J. D dépassé : changement. D écarté par R123 : changement. D écarté par R119 seulement : gardé.

**S107 « le gardien part avant la frappe » (R162 ; R131 à R135 allumées).** La scène S83, tir exact au coin bas droit à 23 m/s (Δ = 2,9403 m, t_g = 0,6204 s), lecture imposée par la scène :
- `bon` : τ = 0,8404 s, C = 1,91 + 3 × (0,8404 − 0,2886) = **3,566 m ≥ Δ : arrêté**, ligne `tir` avec `lecture` « bon ».
- `mauvais` : τ = 0,6204 − 0,0995 − 0,22 = 0,3009 s, C = **1,947 m : but**, `lecture` « mauvais ».
- `sans-regle` : C = 2,606 m : but, aucun champ `lecture`, aucun tirage de plus (empreinte de S83).
- Au nœud central de ce candidat, la chance exacte vaut 1 − 0,71 = 0,29 au lieu de 1.

**S108 « le gardien ferme l'angle » (R163 ; R136, R137, R157 allumées).** Le gardien A1 libre, ballon tenu par B9 figé ; repère du but de A.

| Ballon | a (R163) | Cible R163 | Cible R157 seule |
|---|---|---|---|
| (16 ; 0) | 5,5 (borne ; 7,65 non borné) | (5,5 ; 0) | (2 ; 0) |
| (11 ; 0) | 5,26 | (5,26 ; 0) | (2 ; 0) |
| (8 ; 0) | 3,83 | (3,83 ; 0) | (2 ; 0) |
| (4 ; 0) | 2 (1,91 sous le plancher) | (2 ; 0) | (2 ; 0) |
| (15 ; 15) | 5,48 | (3,93 ; 3,66) (non bornée : 4,26) | (1,44 ; 1,83) |
| (45 ; 0) | 8,34 (R137) | (8,34 ; 0) | (8,34 ; 0) |

- **`il-avance`** (l'autre bouge) : B9 déplacé de (16 ; 0) à (5 ; 0) à 5 m/s (`au_pas` 23). La cible reste à 5,5 jusqu'à d = 11,5 puis recule de 0,478 m par mètre (2,39 m/s) ; à d = 5,75, B9 est à 3 m de la cible et R138 fait fermer (motif `fermeture_gardien`). Le programme donne l'écart gardien–cible pas par pas.

**S109 « le gardien faible a ses réflexes » (D1).** Test de lecture : dans le lot différencié, le gardien de B (`equipe-faible`) a t_r = 0,144 − 0,8 × 0,089 = **0,0728 s** et v_p = **3,8 m/s** ; celui de A, 0,1084 s et 3,4 m/s. L'en-tête du journal ne compte plus `reflexes` parmi les attributs par défaut des gardiens de ce scénario.

**Tests de sens du développeur** :
1. Tout éteint : les empreintes en vigueur le jour du code, au bit près (au 21/12, `LISEZMOI` : graine 42 `6adb.4c65.52ef`, graine 18 `6902.564c.223a` ; chantiers 1 à 4, graine 42, `c76d.2df9.9e10`). S01 à S102 et leurs variantes inchangées.
2. Chaque interrupteur seul ne change que ce qu'il nomme ; R158 sans R135, R159 sans R131, R162 sans R135 et R163 sans R157 : aucune différence.
3. R158 : p estimé ne dépend pas des réflexes ni de l'anticipation du gardien ; A_est est entre 0 et 1 et ne monte jamais quand Δ monte.
4. R159 : à visée égale, une vitesse plus forte ne fait jamais passer le ballon plus bas (z2 ≥ 0).
5. R160 : jamais de rang 3 si le porteur est pressé, si u_P > 16,5 + `ligne.ecart_recul`, ou si un rang 1 ou 2 existe ; jamais un dépassé ; la cible du désigné n'est jamais le ballon.
6. R161 : S106, tests unitaires.
7. R162 : un tirage de plus par geste TIRER, toujours au même rang du flux ; le bon côté ne donne jamais un C plus petit que sans la règle, le mauvais jamais un plus grand.
8. R163 : a entre `avancee_tir` et max(`avancee_max_tir` ; a_R137) ; |v| de la cible ≤ 3,66.
9. Test exact de la fonction unique (S83) avec R162 : pour chacun des 196 nœuds et chacune des deux lectures, la Physique à tirages imposés donne l'issue que la somme exacte a comptée.
10. Deux photos identiques donnent la même décision ; les deux équipes, en miroir, font les mêmes choix.

## 7. Ordre de travail et critères de fin

1. **Programme** : `design-technique` écrit `calculs/corrections_du_diagnostic.py` (S103 à S108, tests 3 à 9 sur leurs scènes) ; le CEO le lance ; on doit lire « RÉSULTAT : aucun écart ».
2. **Code** : d'abord le compteur (a) et D1 ; relever E2 = `--avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective` sur le lot différencié de 20 graines **avec les nouveaux fichiers** (la mesure du diagnostic, faite avant D1, n'est plus la référence) ; puis R158 à R163.
3. **Mesure**, mêmes 20 graines : E2 ; E3 = E2 + `--avec-corrections-du-diagnostic` ; ablations de E3 (sans R158 et R159 ; sans R160 ; sans R161 ; sans R162 et R163). **Depuis le 2026-12-21, E3 se joue sans R161** (elle est hors groupe) ; l'ancienne E3, les six règles, s'obtient en ajoutant `--avec-sortie-gardee`.

**Fini quand** :
- interrupteurs éteints, empreintes d'avant (test 1) ; aucun fichier de test modifié pour masquer quoi que ce soit ; le LISEZMOI relu pour les empreintes et les textes que le lot rend faux (le commentaire « le porteur et la Physique, même fonction » de `ModeleDuTir`, R133, 5) ;
- S103 à S109 montrent leurs constats aux nombres du programme ;
- le compteur (a) est relevé sur E2 et E3 : il nomme la cause des échanges entre centraux ; sur E3, les allers-retours et les désignations par match ne montent pas par rapport à E2 (critère de l'audit) ; **mesure du 2026-12-21 : non tenu avec R161 (72,4 → 1043,5 allers-retours, 735,2 → 1692,5 changements), tenu sans elle (72,9 et 558,4) : R161 est sortie du groupe et à récrire, E3 se lit désormais sans elle** ;
- sur E3, des tirs franchissent la ligne à mi-hauteur et en haut, et le désigné le plus proche du tireur est relevé (compteurs (b) et (c)). **Aucun nombre de buts, de tirs, de cadrés ni d'arrêts n'est attendu.** On les compare après coup aux repères de la fiche 10 (14,7 % / 4,2 %, cadrés 37-42 %, 65 % de tirs sous pression) ; un écart se note pour 2.6 avec le point sans source qu'il met en cause.

## 8. Ce que font les clubs adverses

Les mêmes règles, pour les deux équipes, sur la même photo. Le tireur adverse ignore les réflexes du gardien du joueur comme le tireur du joueur ignore ceux de l'adversaire. Les gardiens des deux camps lisent avec leur propre attribut `anticipation` et le même tirage. Aucune information de plus pour l'ordinateur.

## 9. Trois exemples chiffrés

1. **Cas courant (S103, S107)** : à 16 m, frappe à 23 m/s dans le coin bas. Le tireur la juge imparable (même le gardien le plus vif ne l'atteint pas sans anticipation : 2,85 m contre 2,94 m) ; mais le gardien de la scène part du bon côté 71 fois sur 100 (C = 3,57 m) et arrête. À 18,4 m/s, le tireur ne sait plus si l'arrêt est certain : il le croit arrêté 72 fois sur 100 au nœud central, alors que ce gardien l'arrête toujours.
2. **Cas limite, l'autre bouge (S105)** : B9 conduit à 5 m/s, libre. Jusqu'à 24,5 m, la ligne recule devant lui (R151) ; à 24,5 m, elle ne peut plus reculer : A3, le premier qui peut se placer entre lui et le but, sort ; il a 1,6 s avant que B9 n'entre dans la surface. Dès qu'il est à 4 m, la ligne tient à 16,5 m au lieu de remonter à la hauteur de B9.
3. **Le joueur se trompe** : il met `effort_pressing` au cran 1 pour que « personne ne sorte » et garder un bloc bas intact. Loin de la surface, c'est ce qui se passe ; mais un porteur libre qui arrive à 24,5 m est quand même fermé par le premier défenseur à temps (R160). Le cran 1 ne laisse plus un porteur tirer seul à 8 m ; il retarde seulement le moment où l'on sort.

## 10. Cas limites

- Pas de gardien, ou gardien figé : R158 et R162 ne comptent aucun arrêt (B = 0, comme R135) ; le tirage de R162 est quand même fait.
- C_1 = C_0 (même couverture aux deux bouts : τ ≤ 0) : A_est vaut 1 si Δ ≤ C_0, sinon 0.
- `tir.montee_ref` = 0 : R159 sans effet. Ballon visé en haut à pleine vitesse : au-dessus plus souvent ; le choix de R134 en tient compte.
- R160 : aucun candidat non dépassé (tout le monde est derrière le porteur) : personne, aucune annonce ; le gardien (R138) reste le dernier recours. Porteur qui redevient libre après un dribble : la condition est relue, un nouveau désigné peut sortir.
- R161 : D éliminé (R84) : cas (i). Deux J à égalité pour (iv) : plus petit k, puis course, puis numéro. `marge_relais` = 0 : le plus tôt arrivé reprend à chaque période (proche de R115 sans marge).
- R162 : ballon exactement sur le gardien (|v_b − v_G| ≤ r0) : pas de lecture, champ `lecture` absent ; τ ≤ 0 au mauvais côté : C = r0.
- R163 : ballon sur la ligne de but ou derrière (u_B ≤ 0) : a de R137 ; ballon tout près dans l'axe (d < 4,18 m) : a = 2, et R138 décide de fermer.

## 11. Hors périmètre

Le penalty et son départ anticipé propre (chantier 5). Le lob, la courbe et la gravité du tir (chapitre 7 « Ballon ») : sans eux, un gardien avancé ne peut pas être lobé, d'où la borne de R163. La descente de la ligne dans la surface avec le ballon (R99). L'orientation du corps du tireur (le moteur n'en a pas : R162 la remplace par l'attribut `anticipation`). La réputation du gardien connue par le recrutement ou la vidéo (lecture du jeu, étape 4). Le relâchement du ballon. Le choix tir ou passe face au gardien qui ferme (chantier 3).

## 12. Points sans source et questions pour la Recherche

CD-1 ignorance complète des réflexes ; CD-2 couverture linéaire entre C_0 et C_1 ; CD-3 « souvent » lu comme la médiane (0,91°) ; CD-4 exposant et indépendance de la montée ; CD-5 seuil de R160 au plancher de R151 ; CD-6 rang 3 sans rayon ni filtres ; CD-7 la ligne tient à 16,5 ; CD-8 `marge_relais` 5 pas ; CD-9 u_M pour R123 ; CD-10 départ anticipé hors penalty ; CD-11 q de 0,66 à 0,76 ; CD-12 coût du mauvais côté ; CD-13 `anticipation` comme lecture ; CD-14 placement par la portée de plongeon ; CD-15 borne à 5,5 m ; CD-16 temps de vol hors du placement.

**Pour `recherche-football`** (lire d'abord `recherche/index-recherches-web.md`) :
- (i) Tableaux 3 et 4 de l'étude de 2018 : déplacement vertical du centre de la dispersion selon la vitesse (CD-3, CD-4, et C2-2 avec lui).
- (ii) Départ du gardien avant la frappe en jeu ouvert, et part de bons côtés (CD-10 à CD-12).
- (iii) Distance du gardien à sa ligne au moment d'un tir, selon la distance du tireur (CD-14 à CD-16 ; question (i) du chantier 2).
- (iv) À quelle distance du but le premier défenseur engage-t-il un porteur libre ; part des tirs de la surface pris sans défenseur à 2 m (CD-5, CD-6).

## À VALIDER PAR RAPHAËL

A. **Le tireur ignore tout des réflexes du gardien (R158)**, même d'un gardien célèbre : la connaissance par la réputation viendra avec la lecture du jeu. *Proposition* : garder ; c'est la même ignorance pour l'ordinateur.
B. **Un tirage de chance nouveau : le gardien devine le bon côté ou non (R162).** Le doc dit que le moteur produit le résultat ; ici, une part de l'arrêt devient de la chance, comme sur un vrai penalty. *Proposition* : garder, la source est un fait mesuré (330 penaltys).
C. **D1 change le scénario de mesure** (réflexes 40 et 80) : la mesure du diagnostic ne sert plus de référence. *Proposition* : relever E2 avec les nouveaux fichiers avant toute règle.
D. **Le gardien recule quand l'attaquant approche (R163)**, de 5,5 m à environ 2,9 m entre 11,5 et 6 m, puis ferme à 3 m. *Proposition* : le regarder sur S108 `il-avance` en visionneuse avant de l'allumer dans le jeu.
E. **Ordre de travail** (section 7) : programme, compteur (a) et D1, mesure E2, code, E3 et ablations, puis ton regard sur S105, S106 et S107 en visionneuse.
