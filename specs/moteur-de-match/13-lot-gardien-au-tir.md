# Lot 13 « le gardien au moment du tir » : il va où la passe arrive, garde une place d'où il peut encore bouger, et se pose avant la frappe (R193 à R197)

SOURCE : `jeu/LISEZMOI.md`, « Le lot 12 », écarts 1, 2 et 10 (mesures du 2026-12-22) ; `calculs/gardien_au_tir.py` ; `recherche/tactique/10-tir-et-gardien.md` (section 2) et `12-tete-tir-de-premiere-gardien-coups-de-pied-arretes.md` (G1, G2) ; `recherche/statistiques/05-table-de-reference-du-moteur.md` ; chapitre 7 du doc (« Gardien » : placement sur un arc, sorties) ; code lu : `LeGardienSePlace.cs`, `TirEtGardien.cs`, `ModeleDuTir.cs`, `PresserSurLaPasse.cs`, `MoteurAgents.cs`. Règles voisines : specs 01 (R7, R8, R84, R103), 04 (R126), 05 (R135 à R139), 07 (R157), 08 (R158, R163), 12 (R186, R187).

CE QUE LE JOUEUR CHERCHE À FAIRE : que son gardien soit en place, debout et prêt quand l'adversaire frappe, au lieu de courir après le ballon.

Écrit le 2026-12-22 par `design-tactique`. Spécification seulement : rien n'est codé ni mesuré. **Aucun chiffre n'est visé.** Les nombres des scènes sont faits à la main ; le code fait foi au dernier chiffre.

## En bref, pour Raphaël

| Ce qu'on a vu | Règle | En une phrase |
|---|---|---|
| Il court derrière le ballon pendant la passe | **R193** | Dès que la passe part, il va à la place qu'il lui faudra quand elle arrivera. |
| Il est à 5,3 m de sa ligne même quand le porteur peut servir un partenaire | **R194** | Il ne s'avance que si cela laisse moins de but ouvert, tir immédiat **et** passe suivante compris. |
| Il court encore à 3 m/s à la frappe | **R195** | Il s'arrête quand le ballon arrive au tireur, puis s'ajuste en pas chassés. |
| Courir au moment du tir ne lui coûte rien dans le moteur | **R196** | Pris à contre-pied, il doit freiner avant de plonger. |
| B7 donne le coup d'envoi de la seconde période « éliminé » | **R197** | La mi-temps efface les suites d'un duel. |

Cinq interrupteurs éteints par défaut, une option `--avec-lot-13`, **aucune valeur nouvelle**. Le ballon repoussé par le gardien et la prise dans les pieds n'ont pas de règle : aucune source ne les décrit assez (section 9).

## 1. Diagnostic : d'où viennent les 5,3 m et les 3 m/s

Mesure : graines 18 et 42, lot 12 allumé, 93 tirs cadrés de 12 à 25 m.

1. **Les 5,3 m viennent de R163, et d'elle seule.** Ballon dans l'axe entre 11,5 et 35 m du but, R163 donne toujours 5,5 m, son plafond (S108). R137 ne joue qu'au-delà de 35 m. R138 ne joue qu'à 3 m du porteur (fermer) ou sur un ballon libre (sortir).
2. **Les 3 m/s sont la vitesse de sa place.** À 5,5 m d'avancée et ballon à 16 m, sa place bouge d'environ un tiers du déplacement du ballon. Une passe en travers roule à 10 ou 11 m/s : sa place file à 3 m/s ou plus. Il la suit déjà à l'allure 1. **Le faire courir plus vite ne corrige rien** : il vise la place du ballon d'**aujourd'hui**, qui n'est plus la bonne à l'arrivée.
3. **R163 oublie la passe.** Elle suppose que le porteur va tirer. S'avancer réduit bien l'angle de ce tir, mais allonge le trajet si le ballon change de côté : 4,4 m au lieu de 1,9 m dans S141.
4. **Courir ne coûte rien.** R135 lit sa position, jamais sa vitesse : un gardien lancé vers la gauche plonge à droite aussi vite qu'un gardien arrêté. Sans R196, s'arrêter serait donc une pure perte, et R195 un comportement sans mécanisme.

**Limites de la mesure.** 29 % de buts [13 ; 53] à 0,5 m ou moins de la ligne tireur–centre du but (5 sur 17), 71 % [60 ; 80] plus loin (54 sur 76) : c'est une association, sur peu de tirs, pas un effet isolé. Et le gardien arrêté (1 m/s ou moins) prend encore 4 buts sur 11 : **ce lot peut ne pas suffire** (section 5).

## 2. Comportements réels reproduits

| N° | Comportement réel | Source, fiabilité | Règle |
|---|---|---|---|
| Q1 | Face à l'attaquant seul, le gardien est le plus souvent debout, en position (« set » passif) : 172 cas sur 409, 42 %. Rester ainsi valait environ 11 points de mieux dans l'exemple de l'étude. | arXiv 2202.12259 (fiche 12, G1, G2) : **M** | R195 |
| Q2 | Si l'attaquant contrôle bien, il garde sa position ; au-delà de 3 m, il est prêt à réagir. | FIFA, UEFA (fiche 10 §2) : **M, coaching, qualitatif** | R195 |
| Q3 | Il choisit entre défendre le but et défendre l'espace, sans rester entre les deux. | FIFA (fiche 10 §2) : **M, qualitatif** | R194 (sens seulement) |
| Q4 | Il se déplace pendant que le ballon voyage et il est posé quand le ballon arrive. | **Sans source lue** (L13-1) : les fiches disent « en position » (Q1, Q2), jamais à quel moment il y arrive. | R193, R195 |
| Q5 | Il s'avance moins quand le porteur peut servir un partenaire. | **Sans source lue** (L13-2). La fiche 10 le dit : position au moment du tir, bissectrice et avance, « aucun chiffre lu ». | R194 |
| Q6 | Un corps lancé ne repart pas dans l'autre sens sans freiner. | Physique du mouvement, déjà admise par R8 ; ampleur chez un gardien : **sans source** (L13-4) | R196 |
| Q7 | La pause de la mi-temps dure jusqu'à 15 minutes. Une élimination de duel représente une seconde. | Lois du jeu, loi 7 : **F** | R197 |

## 3. Les règles

**Notations.** Repère du but gardé, comme R157 : (profondeur depuis la ligne ; v), poteaux en v = ±3,66. **Place(Z ; a)** : la cible de R157 pour un ballon en Z et une avancée a, bornes comprises. m, acc, f : vitesse, accélération et freinage maximaux du gardien (R7, avec R139). b = f × 0,1 s. **s** = max(`deplacement.vitesse_arret_net` ; b), la vitesse d'où l'on s'arrête en un pas (R8) : 1,2 m/s à 50. t_r, v_p, r0, r_p, τ_p : R135, 5. « À portée de tir » : à `tir.distance_max` (35 m) ou moins du centre du but.

R193. **Il va où la passe arrive.** Allumée (sans effet sans R136 et R157) : si la photo porte une **passe attendue** de l'autre équipe (`LaPasseAttendue`, spec 04 : passe au sol vers un joueur de champ, point de rencontre W, k_W pas restants), le ballon que lit le gardien est **W**, au lieu de la position du ballon.
1. W se relit à chaque pas sur le vrai ballon : passe déviée ou coupée, il n'y a plus de passe attendue, il revient au ballon.
2. `LaPasseAttendue` se calcule même si R126 est éteinte. R138 garde la priorité (fermer, puis sortir).
3. Il ne perd aucun temps de réaction : comme toute cible de la Décision aujourd'hui (L13-1).
- Passe lobée, centre, dégagement : inchangés, il suit le ballon (hors lot).
- Éteinte : R136, R157 et R163 sur la position du ballon.

R194. **Il ne s'avance pas plus que la passe suivante ne le permet.** Allumée (sans effet sans R163). Z est le ballon tenu par un adversaire P, ou W si R193 joue (P est alors le receveur) :
1. **Les avancées essayées** : neuf, régulières, de `gardien.avancee_tir` (2 m) à a_max, l'avancée que donnent R137 et R163 pour Z. R163 devient un plafond.
2. **Le but ouvert** O(G ; Y), gardien en G, tireur en Y. Pour chaque poteau, dans le plan du gardien (la parallèle à la ligne de but qui passe par G) : e = l'écart en largeur entre G et la droite Y–poteau ; t = la distance de Y à ce point / v_réf ; C(t) = la couverture de R135, 4 avec ses propres attributs. O = le plus grand des deux (e − C(t)), ramené à 0 s'il est négatif. v_réf = `tir.vitesse_plancher` + 0,5 × `tir.vitesse_etendue` (23 m/s : il ne connaît pas la frappe du tireur). Y à la profondeur de G ou plus près de la ligne : O = 0.
3. **Le tir immédiat** : O(Place(Z ; a) ; Z), si Z est à portée de tir ; sinon 0.
4. **La passe suivante** : pour chaque partenaire de champ X de P, à portée de tir et pas hors-jeu (`LimiteDuHorsJeuDeLaPasse`, passe partant de Z) :
   - temps du ballon T = |ZX| / `passe.vitesse_estimee` (13 m/s) ;
   - trajet possible, départ et arrivée arrêtés, avec κ = 1/acc + 1/f : R = T² / (2κ) si T / κ ≤ m, sinon R = m × (T − m × κ / 2) ;
   - il part de Place(Z ; a) vers Place(X ; min(a ; avancée de R163 pour X)) et s'arrête en G_X après min(R ; toute la distance) ;
   - son danger est O(G_X ; X).
5. **Le choix** : l'avancée dont le plus grand danger (points 3 et 4) est le plus petit ; à égalité, **la plus grande** (il ferme l'angle quand cela ne coûte rien).
6. Pas de ballon tenu ni de passe attendue, ou mise en place : a_max.
- Il ne juge pas si la ligne de passe est fermée (L13-2).
- La défense projetée du porteur (`ValeurDuJeu.cs`, l'autre appel de `CibleSurLaBissectrice`) **ne change pas** : elle garde R163. Le porteur ne devine pas ce calcul.
- Éteinte : R163.

R195. **Il se pose avant la frappe.** Allumée (sans effet sans R193) ; seule l'allure change, jamais la cible. R138 garde l'allure 1.
1. **Pendant la passe attendue**, W à portée de tir : il court à l'allure 1, puis freine (allure 0) dès qu'un pas de course de plus l'empêcherait d'être arrêté à l'arrivée du ballon. Soit w sa vitesse et w' = min(m ; w + acc × (1 + `deplacement.part_demarrage`) × 0,1). N(x) = 0 si x = 0 ; 1 si x ≤ s ; sinon 1 + plafond((x − s) / b). Il freine si **k_W − 1 < N(w')**. En retard sur sa place, il s'arrête quand même, là où il est.
2. **Un adversaire de champ tient le ballon à portée de tir** : si sa place est à r_p ou moins (un plongeon), il s'ajuste en pas chassés, allure = min(1 ; `gardien.vitesse_laterale` / m), soit 3 m/s. Plus loin, il court (allure 1) : il n'est pas en place, il doit d'abord y revenir.
- Reparti de l'arrêt après le contrôle, il reste sous s pendant deux pas environ : il est encore prêt si le tir part aussitôt.
- Il n'attend pas un signal du tireur : le moteur n'a pas d'armé de frappe. « Avant la frappe » veut donc dire « à l'arrivée du ballon ». **Sans source** : L13-3 (le seuil r_p).
- Éteinte : allure `gardien_provisoire.allure`.

R196. **Pris à contre-pied.** Allumée (sans effet sans R135 et R186), dans `ModeleDuTir`, donc pour l'arrêt réel **et** la chance d'un tir. w_v est la composante en largeur de sa vitesse sur la photo de la frappe ; x = max(0 ; |w_v| − s).
1. **x = 0 : il est prêt.** R135 tel quel, au bit près.
2. **Sinon il continue pendant sa réaction** : v_G devient v_G + signe(w_v) × x × min(t_g ; t_r). Δ se calcule de là.
3. **Ballon du côté opposé à sa course** (signe de v_b − v_G, v_G déplacé, contraire à celui de w_v) **et** hors de ses bras (|v_b − v_G| > r0) : il freine d'abord, τ = t_g − t_r − x / f. Ballon du même côté, ou sur lui : τ = t_g − t_r.
4. **Ce que voit le tireur** (R158) : la course du gardien se voit, pas ses réflexes. Avec les réflexes 0 puis 1, on obtient deux marges, M₀ = C₀ − Δ₀ et M₁ = C₁ − Δ₁ (chacune avec son t_r aux points 2 et 3). Arrêt estimé : 1 si M₀ ≥ 0 ; sinon 0 si M₁ < 0 ; sinon M₁ / (M₁ − M₀). Avec x = 0, c'est R158.
5. La réduction de coût (e) de `ModeleDuTir.SommeSiElleCompte` suppose un gardien prêt : la couper si x > 0. Le résultat doit rester celui de `SommeDeReference`.
- Seule la largeur compte ; le recul et l'avancée sont ignorés, comme le chemin parcouru en freinant. **Sans source** : L13-4.
- Éteinte : la vitesse du gardien n'est pas lue.

R197. **La mi-temps efface les suites d'un duel** (défaut de logique, sans valeur). Allumée : à l'ouverture de chaque période, avant la photo du coup d'envoi, chaque joueur perd « éliminé jusqu'au pas » (`ElimineJusquAuPas`) et « pas du dernier duel » (`PasDuDernierDuelAuSol`), à l'endroit où la marque « en retour » (R103) est déjà effacée (`MoteurAgents.JouerLeMatch`).
- Le défaut : R5 ne joue aucun pas entre les deux périodes. Une seconde d'élimination commencée à la 45e minute continuait donc au coup d'envoi suivant.
- **Seulement entre deux périodes.** Sur une touche ou une faute, le temps s'écoule vraiment : R84 ne change pas. Les éliminés au départ d'une situation (`elimines_au_depart`) ne sont pas touchés.
- Éteinte : l'élimination se prolonge.

**Ordre pour le gardien** : R138 fermer ; sinon ballon lu (R193), avancée (R194), cible (R157), allure (R195) ; puis la Physique (R138 sortir, R8) ; au tir, R135 avec R196. **Hasard** : aucun tirage ajouté ni retiré. **Mémoire** : aucune. **Miroir** : tout est écrit dans le repère du but gardé.

## 4. Données

**Aucune valeur nouvelle, aucun attribut nouveau.** Réemployées : `gardien.avancee_tir`, `gardien.avancee_max_tir`, `gardien.vitesse_laterale`, `tir.distance_max`, `tir.vitesse_plancher`, `tir.vitesse_etendue`, `passe.vitesse_estimee`, `deplacement.*`. Le nombre d'avancées essayées (neuf) est une finesse de calcul, à écrire en constante. Tout est caché au joueur.

| Règle | Propriété | Clé `regles_allumees` | Exige (sinon sans effet) | Agent |
|---|---|---|---|---|
| R193 | `AvecGardienQuiSuitLaPasse` | `gardien_suit_la_passe` | R136, R157 | `tech-moteur-ia` |
| R194 | `AvecGardienQuiGardeLaPasse` | `gardien_garde_la_passe` | R163 | `tech-moteur-ia` |
| R195 | `AvecGardienPose` | `gardien_pose` | R193 | `tech-moteur-ia` |
| R196 | `AvecContrePiedDuGardien` | `contre_pied_du_gardien` | R135, R186 | `tech-moteur-physique` (`ModeleDuTir`) |
| R197 | `AvecPauseQuiEffaceLesDuels` | `pause_efface_les_duels` | — | `tech-moteur-physique` (`MoteurAgents`) |

**Option** `--avec-lot-13` : les cinq. Refusée sans les neuf options `--avec-pressing-sur-la-passe --avec-tir-et-gardien --avec-valeur-du-jeu --avec-defense-collective --avec-corrections-du-diagnostic --avec-valeur-de-la-possession --avec-contacts-et-duels --avec-jeu-ouvert --avec-lot-12`, avec la commande entière dans le message. `match`, `rejouer` et `lot --differencie` l'acceptent ; un test le vérifie. Le programme `mesure_valeur_de_la_possession` accepte chaque règle séparément (`+193` … `-197`, `l13` pour les cinq).

## 5. Compteurs et auto-évaluation

Hors journal, bloc « Lot 13 (R193 à R197) ». Au pas de chaque frappe, par bande de distance (0-6, 6-12, 12-18, 18-25, 25 m et plus), comptés aussi lot éteint :
- (a) avancée du gardien ; écart à la ligne tireur–centre du but ; écart à sa place ; vitesse (part à s ou moins) ;
- (b) buts et arrêts sur tirs cadrés, gardien prêt (x = 0) ou non, à 0,5 m ou moins de cette ligne ou plus loin ;
- (c) R194 : avancées choisies, et part où le danger retenu est la passe ;
- (d) R195 : arrivées du ballon à portée de tir, part où il est arrêté, distance qui lui manquait ;
- (e) R196 : tirs à contre-pied, et leurs buts.

`gardien_au_tir.py` sur les graines 18 et 42 donne le « avant / après » dans la même mesure que le diagnostic.

**Contrôle du comportement, par oui ou non** (c'est lui qui dit si le lot fait ce qu'il annonce) : le gardien est-il plus souvent arrêté à la frappe ? plus près de la ligne tireur–but ? s'avance-t-il toujours quand le porteur est seul ?

**Après coup, contre la table 05 ; on compare, on ne règle rien.**

| Mesure | Réel | Lot 12 (`base`) | Si l'écart reste, chercher dans |
|---|---|---|---|
| L3 buts par équipe | 1,2 à 1,5 | 19,8 | (b), puis les occasions elles-mêmes |
| L4 buts par tir dans la surface | 14,7 % | 67,0 % | défenseur à la réception (audit 3, C5) |
| L4 buts par tir hors surface | 4,2 % | 17,1 % | (a), (b) ; si près de 0 : gardien masqué, ballon relâché |
| L2 part cadrée | 35 à 41 % | 74,7 % | dispersion ballon vivant ; pas ce lot |
| L1 tirs par équipe | 11,5 à 14 | 36,3 | valeur des passes ; pas ce lot |
| L4, L5 part des tirs hors surface | 31,7 à 38 % | 24,9 % | R187, R189 |
| L24 corners | 4,6 à 5,7 | non relevé | ballon repoussé (section 9) |
| L11 réussite des passes | 77 à 86 % | non relevé ici | à ne pas casser |

**Mesuré le 2026-12-22, lot 13 allumé (`base`, graines 3 à 12 ; détail et ablation au LISEZMOI, section du lot 13)** : buts par équipe 14,25 ± 1,11 ; buts par tir dans la surface 51,0 % [46,6 ; 55,4], hors surface 18,2 % [13,4 ; 24,1] ; part cadrée 73,0 % ; tirs par équipe 34,3 ; part hors surface 28,9 % ; corners : aucun dans les journaux lus ; réussite des passes : non relevée. Les trois questions du contrôle : oui, oui, oui (à 1,2 m/s ou moins à la frappe 70,9 % du temps contre 13,1 % ; à 0,87 m de la ligne contre 1,31 m ; `s140-seul` : il sort). Par ablation, c'est R194 qui porte la baisse ; sans elle, R193 et R195 font monter les buts (22,90).

**À annoncer avant de coder** :
- **Le point près du poteau reste un but.** À 15 m, 23 m/s, visée à 0,41 m du poteau : gardien arrêté, en place à 2 m, Δ ≈ 2,9 m contre C ≈ 2,5 m. Le lot corrige les gardiens mal placés, pas cette géométrie.
- **R196 seule peut faire monter les buts** : elle enlève au gardien un avantage gratuit. C'est attendu, et ce n'est pas une raison de l'éteindre.
- **Son démarrage est peut-être trop lent** : 5 m en 1,5 s environ à l'attribut 50, contre 1,22 s mesurées chez des jeunes gardiens (fiche 10, **f**). Un signal pour `design-equilibrage` ; ce lot n'y touche pas.

## 6. Validation : situations S140 à S146

Repère du but gardé : (profondeur ; v). L'équipe A attaque, B1 garde ; u = 105 − profondeur. Attributs 50, taille 180 : m = 7 m/s, acc = 4, f = 6, s = 1,2 m/s ; t_r = 0,0995 s, τ_p = 0,289 s, r0 = 0,90 m, r_p = 1,91 m. Toutes les règles d'avant allumées ; chaque scène a sa variante `sans-regle`. **Si une scène ne montre pas ce qu'elle annonce, on change ses positions, jamais le constat ni une valeur.**

**S140 « seul, il sort ; à deux, il garde » (R194).** A10 tient le ballon en (20 ; 0), figé ; A9 en (14 ; 12), figé, en jeu (un défenseur B4 figé en (10 ; −15)). B1 libre.

| Avancée | Tir immédiat de A10 | Passe à A9 (T = 1,03 s, R = 1,28 m), puis tir | Plus grand danger |
|---|---|---|---|
| 2 m | e = 3,29, C = 3,13 : 0,16 m | place à 1,79 m ; e = 3,42, C = 2,62 : 0,81 m | **0,81 m** |
| 5,5 m | e = 2,65, C = 2,67 : 0 | place à 4,15 m ; e = 5,49, C = 2,09 : 3,40 m | 3,40 m |

- Allumée : B1 se pose en **(2 ; 0)**. `sans-regle` : (5,5 ; 0).
- `seul` : A9 retiré : (5,5 ; 0). `en-retrait` : A9 en (33 ; 0) : sa place reste dans l'axe, son tir est couvert : (5,5 ; 0).
- **Confirmé par le moteur (2026-12-22, `s140-*`, graine 1).** Positions finales : allumée (2,00 ; 0), `sans-regle`, `seul` et `en-retrait` (5,50 ; 0). T = 1,032 s, R = 1,278 m. Dangers calculés par le code : à 2 m, tir 0,16 m et passe **0,80 m** ; à 5,5 m, tir 0 et passe **3,38 m** (le tableau, fait à la main, donnait 0,81 et 3,40 : 1 à 2 cm d'arrondi, même choix). B1 est libre et part de (4 ; 0) ; quarante pas.

**S141 « il part avec la passe » (R193 et R194 ; l'autre bouge).** A7 en (20 ; −8) passe au sol à A10 en (20 ; 8), figé, qui contrôle. La passe met 1,5 s environ. B1 part de sa place.
- Allumées : de (1,86 ; −0,95) à (1,86 ; +0,95), 1,90 m. En 1,5 s il peut en faire 2,7 : **il est à sa place, arrêté, quand le ballon arrive.** Sa cible est la bonne dès le premier pas du vol.
- `sans-regle` : de (5,13 ; −2,22) à (5,13 ; +2,22), 4,44 m : sa place file à 3 m/s, il la suit en retard et court encore à la réception.
- `r193-seule` : 4,44 m à faire, 2,7 possibles : il part du bon côté mais n'arrive pas. Il faut les deux règles.
- `coupee` : B6 intercepte à mi-chemin : B1 revient à la place du vrai ballon.
- **Confirmé par le moteur (2026-12-22, `s141-*`, graine 1), scène ajustée.** Un joueur figé ne touche pas le ballon : A10 est donc libre, posté en (20 ; 10,35), et vient au ballon (il le contrôle au pas 13, en (19,95 ; 7,32)) ; dans `coupee`, B6 est libre en (20 ; 2) et coupe au pas 7. Allumées : B1 est **à l'arrêt (0 m/s) au pas 13**, en (1,87 ; +0,93), à 0,05 m de sa place. `sans-regle` : 3,5 m/s à la réception, 1,17 m lui manquent. `r193-seule` : 3,6 m/s, 0,95 m lui manquent. `coupee` : il revient vers la place du ballon tenu par B6. Le nombre de pas que la passe annonce (k_W) bouge d'un pas en cours de vol quand le receveur vient au ballon (12, 11, 11, 10, …, 4, 2, 1).

**S142 « en retard, il se pose quand même » (R195 ; l'autre bouge).** S141, B1 posté au départ en (5 ; −3) : sa place est à 5,0 m.
- Allumée : il court, freine, et il est **à l'arrêt au pas où le ballon arrive**, à 2,3 m environ de sa place ; ensuite il court, puis finit en pas chassés dès que sa place est à 1,91 m ou moins. `sans-regle` : il est encore lancé à la réception.
- **Mesuré par le moteur (2026-12-22, `s142`, graine 1) : un écart, signalé et non corrigé.** Allumée : cinq pas de freinage ; au pas où A10 contrôle, B1 est à **0,60 m/s** (à s ou moins, donc prêt au sens de R196, mais pas à 0) et à **2,41 m** de sa place. Cause : il freine pour le pas que la passe annonce (k_W), et le receveur, qui vient au ballon, l'a pris un pas plus tôt. A10 tire ensuite au pas 15 et marque. `sans-regle` : 4,0 m/s à la réception ; il atteint sa place au pas 20. Le constat « il se pose » tient (0,60 contre 4,0 m/s) ; « à l'arrêt » au pas exact ne tient que si la passe arrive au pas annoncé (S141 : oui). En match (graine 42) : à l'arrêt 65 % des arrivées, à s ou moins 89 %. **À trancher par l'auteur : viser le pas annoncé (code actuel, lecture de la règle) ou un pas plus tôt.**

**S143 « à contre-pied » (R196).** Le tir de S132 : 23 m, 23 m/s, v = +3,16 au ras du sol, z1 = z2 = 0 ; B1 à 5,5 m, ballon à 2,40 m de lui dans son plan, t_g = 0,768 s.

| Course de B1 en largeur | Δ | C | Issue |
|---|---|---|---|
| arrêté, ou 1,2 m/s | 2,46 m | 3,05 m | arrêté |
| 3 m/s vers le ballon | 2,29 m | 3,05 m | arrêté |
| 3 m/s à l'opposé (0,18 m de dérive, 0,30 s de freinage) | 2,64 m | 2,15 m | **but** |

- `sans-regle` : arrêté dans les trois cas. Si une situation ne peut pas imposer cette vitesse à un gardien qui décide, c'est un test direct de `ModeleDuTir` sur une photo construite.
- **Confirmé par le moteur (2026-12-22, `s143`, `s143-vers-le-ballon`, `s143-pret`, `s143-sans-regle`, graine 1).** La situation impose la vitesse (B1 libre, vitesse de départ donnée ; la frappe du pas 1 lit la photo de départ). À l'opposé : x = 1,8 m/s, dérive 0,18 m, freinage 0,30 s, Δ = 2,64 m contre C = 2,15 m : **but**. Vers le ballon : 2,29 contre 3,05 : arrêté. `pret` (1,2 m/s à l'opposé) : 2,46 contre 3,05 : arrêté, même empreinte que S132. `sans-regle` (3 m/s à l'opposé, R196 coupée) : arrêté.

**S144 « il suit le dribble » (R195, 2 ; l'autre bouge).** A7 seul, déplacé avec le ballon de (15 ; −15) à (15 ; +15) à 5 m/s. Au centre, la place de B1 bouge à 1,8 m/s environ : il la suit sans dépasser 3 m/s. À 1,8 m/s il n'est pas tout à fait prêt (x = 0,6) : un tir à contre-pied lui coûte 0,1 s.
- **Confirmé par le moteur (2026-12-22, `s144`, `s144-sans-regle`, graine 1).** Allumée : la vitesse de B1 ne dépasse jamais **3,000 m/s** ; quand A7 passe au centre elle est de 1,74 à 1,99 m/s. `sans-regle` (R195 coupée) : jusqu'à 3,59 m/s.

**S145 « la mi-temps efface le duel » (R197).** Test du moteur : la graine 9 de l'écart 10 du lot 12 (commande au LISEZMOI, avec `+197` ajouté à la liste des règles). Allumée : « Anomalies techniques : 0 », la passe du coup d'envoi part sans refus. Éteinte : les quatre refus des pas 20101 à 20104. Plus un test direct : un joueur éliminé au dernier pas de la période 1 ne l'est plus à l'ouverture de la période 2 ; éliminé juste avant une touche, il le reste.
- **Confirmé par le moteur (2026-12-22 ; pas de fichier de situation : c'est un test, `S145_R197_LaMiTempsEffaceLeDuel`).** Match de cinq minutes, graine 52 : à l'ouverture de la seconde période, un joueur est encore éliminé et deux sont dans le délai entre deux duels ; R197 allumée, plus aucun ; éteinte, ils le restent. Graine 18 : A3, éliminé jusqu'au pas 4402, le reste après le ballon mort du pas 4399 (sortie de but), règle allumée ou non. Graine 1 (rien à effacer) : même empreinte avec et sans R197. Par commande, graine 9 (programme de mesure, règles `e3,lot,c5,jo,+186,+187,+188,+189,+190,-188`) : éteinte, « Anomalies techniques : 4 » (B7, pas 20101 à 20104, empreinte `a29f.1e68.9edb`) ; avec `,+197`, « Anomalies techniques : 0 » (empreinte `7a78.b7cb.6943`) ; à l'ouverture de la seconde période, un joueur était encore éliminé et deux dans le délai. La commande est au LISEZMOI, section du lot 13.

**S146 « les scènes d'avant tiennent »** : S85, S86, S87, S101, S108, S132 et S133 rejouées avec le lot. Un constat perdu est expliqué par ablation avant tout code de plus.
- **Confirmé par le moteur (2026-12-22, `s146-*`, graine 1).** `s146-s85`, `-s86`, `-s87`, `-s132`, `-s133` : même empreinte que la scène d'origine. `s146-s101` et `s146-s108` : le gardien garde sa place ((1,44 ; 1,83) et (5,5 ; 0)), le constat tient ; seule son allure change (pas chassés de R195 sur le dernier mètre), donc l'empreinte.

**Tests de sens** :
1. Tout éteint : les empreintes du LISEZMOI du jour, au bit près, pour chaque groupe d'options. S01 à S139 inchangées. Aucun test affaibli.
2. Chaque interrupteur seul ne change que ce qu'il nomme ; sans la règle exigée, aucune différence. R197 seule : même empreinte pour tout match sans élimination ni duel dans la dernière seconde de la première période.
3. R194 : jamais moins de `gardien.avancee_tir`, jamais plus que R163 et R137 ; ajouter un partenaire de P ne fait jamais baisser le plus grand danger calculé.
4. R195 : à l'arrivée d'une passe à portée de tir, non déviée, il est arrêté, s'il pouvait l'être quand la passe est partie.
5. R196 : à vitesse s ou moins, même arrêt que R135 au bit près ; à contre-pied, jamais plus couvert qu'à l'arrêt. Test exact des 196 nœuds rejoué avec un gardien à 3 m/s des deux côtés ; mêmes sommes avec et sans réductions.
6. Miroir gauche-droite et miroir des deux équipes ; deux photos identiques, même match.

## 7. Ordre de travail et critères de fin

1. **Code** : R197, puis R196 (`tech-moteur-physique`), puis R193, R194, R195 (`tech-moteur-ia`). `ModeleDuTir.cs` est partagé : pas deux agents dessus en même temps ; R194 lui demande sa couverture, elle ne la recopie pas.
2. **Mesure cumulée**, `base` graines 3 à 12 et `differencie` graines 1 à 20 : L0 = tout jusqu'au lot 12 ; L1 = + R193 ; L2 = + R194 ; L3 = + R195 et R196 (ensemble : l'une sans l'autre n'a pas de sens) ; L4 = + R197. Puis L4 sans chacune.
3. **Textes** dans la même tâche : en-têtes de `LeGardienSePlace.cs`, `ModeleDuTir.cs`, LISEZMOI ; `specs/modele-de-donnees.md` (cinq clés) par `design-technique`.

**Fini quand** : `cd jeu && ./simu verifier` est vert en entier ; S140 à S146 montrent leurs constats ; L0 à L4 sont au LISEZMOI avec leurs intervalles à 95 % ; le contrôleur de réalisme répond par oui ou non, sur deux matchs, aux trois questions de la section 5 ; chaque couloir encore dépassé a une cause nommée.

## 8. Ce que le joueur voit, ce que font les clubs adverses, exemples, cas limites

**Ce que le joueur voit.** Aucun réglage nouveau, aucune vérité affichée. En visionneuse : le gardien glisse dès que la passe part, s'arrête quand elle arrive, sort vers un porteur seul, reste près de sa ligne quand un second attaquant attend.

**Les clubs adverses** suivent les mêmes règles sur la même photo. Le tireur voit la course du gardien, jamais ses réflexes.

**Trois exemples.**
1. *Cas courant (S141)* : une passe de 16 m en travers. Hier, 4,4 m à faire, tir pris en courant. Demain, 1,9 m, et il attend la frappe.
2. *Cas limite (S142)* : trop loin de sa place, il s'arrête quand même. Il laisse un côté ouvert, mais il peut plonger des deux côtés.
3. *Le joueur se trompe* : il laisse deux attaquants sans marquage. Son gardien reste à 2 m de sa ligne pour garder la passe, et le porteur profite d'un angle plus grand. La faute est dans la défense, pas dans le gardien.

**Cas limites.**
- Pas de gardien, ou gardien figé : rien.
- acc ou f nul : R = 0 (R194) ; il ne court pas (R8).
- Ballon sur la ligne de but ou derrière : a de R137 (R163, 4), R194 ne joue pas.
- Passe qui n'atteint jamais son receveur : W est le point que rend `LaPasseAttendue`, il y va.
- Passe trop courte pour s'arrêter à temps (déjà lancé) : il freine dès le premier pas ; R196 dit ce que cela coûte.
- Porteur à 3 m ou moins, seul : R138 ferme, à l'allure 1.
- Tir contré ou contrôle raté : plus de passe attendue, il relit le ballon.

## 9. Hors périmètre, et pourquoi le ballon repoussé attend

**Aucune règle pour l'arrêt non capté ni pour la prise dans les pieds.** Aujourd'hui, tout arrêt est capté (33 sur 33 dans une graine, audit 3), donc jamais de rebond ni de corner sur arrêt : un vrai manque. Mais :
- **Claquette, rebond, corner** : les fiches 10 et 12 ne disent rien de la part des arrêts captés, repoussés ou déviés, ni d'où va le ballon. L'inventer déciderait du nombre de secondes chances.
- **Prise dans les pieds** : la fiche 12 dit seulement qu'elle est rare (environ 5 % des un-contre-un, G1) ; sa réussite et sa fréquence à 1 m sont « non trouvées ». R138 continue donc de fermer sans prendre le ballon.

Aussi hors lot : penalty (R162), centres et ballons lobés, gardien masqué, courbe, armé de frappe, défenseur qui ferme à la réception (audit 3, C5 : lot 14, `14-lot-fermer-le-tireur.md`).

## 10. Points sans source et questions pour la Recherche

- **L13-1** il part dès la passe, sans temps de réaction, et sait qui la recevra. **L13-2** le compromis entre le tir et la passe ; le plus grand danger comme critère ; lignes fermées ignorées ; tir de référence à 23 m/s. **L13-3** pas chassés à moins d'un plongeon de sa place. **L13-4** dérive pendant la réaction, freinage de R8 avant un plongeon.

1. **Position et mouvement du gardien au moment du tir** : distance à sa ligne et à la bissectrice selon la distance du tir ; part des tirs où il est arrêté ; quand il se pose par rapport au contrôle du tireur (L13-1 à L13-3).
2. **Ce que devient un arrêt** : part capté, repoussé en jeu, dévié en corner ; selon la distance, la vitesse, ou l'extension du gardien ; part des buts marqués sur ballon repoussé.
3. **Prise dans les pieds** : distance de déclenchement, réussite, fautes.
4. **Coût d'un contre-pied** : temps perdu par un gardien en mouvement qui plonge de l'autre côté (L13-4).
5. Accélération sur 5 m et vitesse en pas chassés de gardiens professionnels.

## À VALIDER PAR RAPHAËL

A. **Le gardien reste plus près de sa ligne quand le porteur peut servir un partenaire (R194)**. Aucune source lue ne le chiffre. *Proposition* : oui, avec son interrupteur, et question 1 à la Recherche ; *autre choix* : garder R163 seule et le laisser à 5,5 m.
B. **En retard, il s'arrête quand même (R195)** au lieu de continuer à courir. *Proposition* : oui, c'est le sens de Q1 et Q2.
C. **Les arrêts restent tous captés** jusqu'à la réponse de la Recherche (question 2). *Proposition* : attendre ; c'est le premier manque à traiter ensuite chez le gardien.
