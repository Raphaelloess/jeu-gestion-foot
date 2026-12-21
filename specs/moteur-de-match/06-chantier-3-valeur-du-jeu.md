# Chantier 3 : la valeur du jeu du porteur (R140 à R148)

> **RELECTURE TECHNIQUE — 2026-12-21** (`design-technique`)
>
> **VERDICT : codable**, avec les lectures P1 à P9 ci-dessous (appliquées dans le programme ; `design-tactique` peut les changer d'une ligne). **Les constats de S89, S90 et S92 `couvert` risquent de ne pas tenir** : à la main, une conduite vers le but ou un dribble garde la meilleure note (voir P3). Programme : `calculs/valeur_du_jeu.py`, **jamais lancé** (le CEO le lance ; on doit lire « RÉSULTAT : aucun écart »). Les nombres marqués « programme » sont à recopier depuis ses lignes « À REPORTER ».
>
> **RÉPONSES AUX POINTS A À G** (données par `design-technique` le 2026-12-21, sur demande du CEO, pour que le code ne soit pas bloqué ; **Raphaël peut revenir sur chacune**, un interrupteur par règle le permet) :
> - **A. Oui** : tout en probabilité de but, le tir sur sa chance brute. C'est l'unité des modèles de valeur du football (xG, xT) et la lettre du chapitre 7.
> - **B. Oui, B maintenant** : une carte mesurée sur nos propres matchs reproduirait les défauts actuels du moteur ; la carte « par simulation » viendra après les chantiers 1 à 4.
> - **C. Oui, un seul presseur imaginé** : en vrai, le joueur le plus proche sort et le bloc tient sa forme ; c'est aussi ce que fait notre défense aujourd'hui. À revoir au chantier 4.
> - **D. Oui, le centre ne vaut que la remise** : le moteur n'a pas de tête au but ; lui donner une valeur qu'il ne sait pas produire ferait centrer pour rien. Tête au but au chantier 5 ou 6, puis rejouer S93.
> - **E. Oui, mise à l'échelle × e** : chaque curseur garde son poids relatif d'aujourd'hui (aucun réglage tactique ne change de sens).
> - **F. Oui, R147 ici** : l'ailier qui longe la touche puis centre est le geste de base de l'aile (A17, A24) ; sans lui, R146 n'a pas sa situation.
> - **G. Oui, cet ordre** : programme, puis R140 à R143, puis R144 à R148, puis le regard de Raphaël sur S88, S90, S92, puis le lot de 20 graines sans rien régler.
>
> **ÉCARTS CORRIGÉS DANS CE TEXTE** : (1) S88 : A9 en (72 ; 0) est **hors-jeu** (B5 en 71 est l'avant-dernier adversaire, gardien compris) : la passe vers A9 n'est pas une option ; le gardien B, non placé, est posé sur sa cible R137 (96,66 ; 0). (2) S88 : les notes des passes étaient faites au receveur ; R141 les prend à la rencontre W (et E = W) : nombres du programme. Le p de la passe vers A10 (0,195) ne comptait pas W : pr_X y vaut près de 0,9 (B6 à 0,4 m de W). (3) S89 : A11 est à 46 m de A7, **hors de vue** à `vision` 50 (portée 40 m) : A7 a `vision` 70. (4) S90 : B5 mesurait la ligne A10 → A9 ; la passe vise D, devant la course (R37) : B5 était à 1,65 m de cette ligne et la passe était ouverte dès le pas 2. B5 est posé **par le programme** sur la ligne A10 → D. (5) « C'est la forme de R34 » : B est plancher + (max − plancher) × (…)², pas max(plancher ; max × (…)²) ; les nombres de B écrits sont justes. (6) R142, 4 citait R138 dans Π : Π n'emploie que la cible « tenir » (R136, R137). (7) S93 et S94 : positions manquantes données (B2 en (80 ; 24) ; B6 en (91 ; 0)).
>
> **À PRÉCISER (`design-tactique`, lecture appliquée dans le programme entre parenthèses)** :
> - P1. Temps d'accès « de 2.2f » dans R142 et pour le presseur d'une passe : distance moins `controle.rayon` ? (oui, comme 2.2f ; le presseur rejoint K_P lui-même).
> - P2. Le temps du presseur pour atteindre X_k (R142, 2) : depuis sa place de la photo, avec r et v0 projetée sur la direction de X_k ? (oui).
> - P3. **Le point qui décide des scènes.** R142 donne aux « autres » leur réaction de passe (0,7 s), même quand le porteur garde le ballon : un défenseur à 2 m du chemin d'une conduite laisse passer le porteur. À la main, la conduite vers le but de S90 vaut ≈ 0,066 contre ≈ 0,03 pour l'attente, celle de S89 ≈ 0,015 contre ≈ 0,011 pour le renversement, et dans S92 `couvert` le dribble (≈ 0,015) bat encore conduites, centre et temporisation (≈ 0,009 ; 0,006 ; 0,006) faute d'autre option. *Proposition* : réaction nulle pour tous quand le porteur garde le ballon (il est déjà vu) ; le programme calcule les deux lectures (dernière section). Puis changer les scènes qui ne montrent pas leur constat (S92 `couvert` a besoin d'un partenaire à servir).
> - P4. R141, 2 : t_D du dribble quand R145 est éteinte (même formule, X non exclu).
> - P5. R144 : sur Φ, la pression du porteur et Π sont lues sur Φ (oui).
> - P6. R146, 2 : un seul bornage, bornerP(brut de R43 − `passe.perte_pression` × pression).
> - P7. S94 : « un défenseur désigné part de 6 m » : B6 de s59 avancé en (91 ; 0).
> - P8. **Signal, pas un blocage** : sans presseur qui arrive, Q(P0, Δ) contient la même chance de tir que tirer tout de suite : attendre ne coûte que l'usure, et le choix tir ou temporisation se joue au nombre de candidats (81 contre 3). C'est ce que montrera S94 `il-reste`.
> - P9. Désigné non dit dans S90 et S91 : aucun (personne ne sort dans Π pour la temporisation et les conduites).
>
> **DÉCISIONS DE CODE (`tech-moteur-ia`, sans changer le comportement)** :
> 1. Π se construit comme une copie de la photo (`PhotoDeLInstant` et `JoueurVu` sont des records : `with`), receveur à vitesse nulle ; Qtir appelle `ModeleDuTir.SommeDeLaChance` pour les 3 points, **pas** `ChoisirLaVisee`, dont le cache (photo par référence) sert la note, R113 et le geste du vrai tir.
> 2. Les passes de Φ (R144) passent par un chemin à part : elles n'ajoutent rien à `options`, `prevues` ni `details`, et ne tirent rien ; sinon R104 et R48 se décalent d'un rang.
> 3. Coût : environ 30 appels réduits à `ChanceDuTir` par décision dans le dernier tiers (3 × 196 trajectoires chacun, soit 17 640, à peu près un second calcul du tir à 81 candidats). Réductions exactes, à mesurer avant et après (compteur (e)) : (a) Qtir seulement à 35 m ou moins, Qcourse seulement si un X_k existe ; (b) calculer B, puis Qcourse, puis Qtir, et sauter la boucle de contre d'un point quand sa somme sans contre ne dépasse pas max(B ; Qcourse) (Q est un max : inchangé) ; (c) Qadv(P0) une fois par décision (conduites, dribble, temporisation, même E, Π au temps 0) ; QtirAdv seulement à 35 m ou moins de notre but ; (d) la cible du gardien et sa course pour un même (P, t) une seule fois ; (e) **R104** : `Lire` appelle `Evaluer` avant de savoir s'il y a un candidat ; calculer d'abord les passes prévues et les retards (bon marché), et ne demander les notes complètes que s'il y a au moins un candidat (aucun tirage sinon : exact). Ne pas élaguer une option par une borne : R104 lit toutes les notes.
> 4. **Effet sur R104** : les notes lues deviennent des probabilités ; `lecture.ecart_evident` et `lecture.bruit` × e (0,00417 chacun). R147 et R146 changent le nombre d'options, donc le nombre de tirages de lecture : empreintes changées seulement interrupteurs allumés.
> 5. R148 allumée : le geste TIRER garde le paramètre `repli` à « non » (ne pas passer par `SansTirDeRepli`, qui retire le champ).
> 6. Notes du porteur : champs de plus dans `OptionNotee` (modèle de données, section 12).
>
> **CONTRADICTIONS** : aucune avec `05-chantier-2` (R140 lit `ChanceDuTir` sur la somme brute, comme R134 codée). R113 et R148 : exclusives par construction. Les règles défensives gardent R34 (voulu, chantier 4).
>
> **AJOUTS AU MODÈLE DE DONNÉES** (2026-12-21) : 3 valeurs proposées, domaines `menace` et `course`, unité « probabilité », 12 valeurs mises à l'échelle, 9 clés `regles_allumees`, option `conduite_aile` (4.6) ; champs des notes du porteur et compteurs `valeur_du_jeu.*` (12). Valeurs ajoutées au tableau de `01-etapes-1-2.md`.

SOURCE : audit du moteur du 2026-12-20 (`memoire/audit-moteur-2026-12-20.md` : partie 1, problème 2 ; cause C-B ; axe 1 (causes 2 et 4, « avantages structurels ») ; axe 3 (causes 1, 4 et « progression territoriale ») ; axe 5 (centres, dribbles) ; matrice, problèmes 3, 6, 8, 9, 12 ; S2 ; chantier 3) ; chapitre 7 du doc (« Décision du porteur » : « note d'une option : gain attendu multiplié par la probabilité de réussite, moins le risque pondéré » ; « gain attendu : une carte de valeur du terrain [...] donne pour chaque zone la probabilité de marquer dans les secondes qui suivent » ; « Duels et défense » : « le duel dribble contre tacle se résout par les attributs, l'angle et l'écart de vitesse ») ; `recherche/tactique/06-dribbler-tirer-de-loin.md` (T1, T2, T4, S1, S2, S4, S5) ; `recherche/tactique/08-comportements-defense-attaque.md` (sujets 5, 6, 7, 8 : A10, A11, A13, A15, A16, A17, A19, A20, A24) ; `recherche/tactique/09-principes-de-raphael-defense.md` (collectif 2 : le bloc coulisse et libère le côté opposé) ; `recherche/tactique/10-tir-et-gardien.md` (sections 1 et 3) ; `recherche/statistiques/04-passes-controles-choix.md` (section 3 : P6, P10). Règles voisines : `01-etapes-1-2.md` (R32 à R49, R83, R84, R86, R104, R110, R113), `04-chantier-1-pressing-sur-la-passe.md` (R126), `05-chantier-2-tir-et-gardien.md` (R133 à R138, la fonction `ChanceDuTir`).

CE QUE LE JOUEUR CHERCHE À FAIRE : que son porteur juge une situation comme un vrai joueur : il tire quand la chance est réelle, il avance quand il a de l'espace, il ressort par l'arrière ou change d'aile quand l'avant est fermé, il attend le partenaire qui se démarque, il provoque le défenseur seul et il centre quand l'aile est libre et que la surface est occupée.

Écrit le 2026-12-21 par `design-tactique`. Spécification seulement, rien n'est codé. **Aucun chiffre n'est visé** : parts de passes, tirs, dribbles et centres sont des signaux à comparer aux sources après coup, jamais des réglages.

## 0. Le défaut et ce que le lot change

| Défaut constaté (audit, code lu le 2026-12-21) | Règle | En une phrase |
|---|---|---|
| Un but vaut 1,0 (`tir.valeur`) et le meilleur lieu 0,3 (`valeur.max`) : deux unités dans la même comparaison (C-B) ; et `bornerP` donne au moins 0,05 à tout tir | **R140** | Toutes les notes sont des **probabilités de but** : un tir vaut sa chance brute (`ChanceDuTir`), un lieu vaut la chance que l'équipe marque à partir de lui. |
| `ValeurDuLieu` ne lit que la distance au but (R34) | **R141** | La valeur d'un lieu lit la défense : la chance de tir qu'il offre **au moment où le ballon y arrive**, avec le défenseur qui sort, le gardien qui se replace et la pression. |
| Rien ne dit qu'un receveur est seul derrière la ligne | **R142** | La course libre : jusqu'où le receveur peut conduire vers le but avant qu'un défenseur l'atteigne, et la chance de tir au bout. |
| La perte coûte la même chose devant n'importe quelle défense | **R143** | La perte vaut la chance de tir que l'adversaire aurait au lieu de la perte, face à notre défense. |
| La temporisation n'a pas de valeur propre (axe 1) | **R144** | Garder le ballon vaut aussi la meilleure passe dans une demi-seconde : le partenaire qui se démarque. |
| Dribble : p = 0,45 par une formule à part (R47), jamais choisi (4 par match) | **R145** | Le dribble est estimé par la formule même du duel (R83) et vaut ce qu'on trouve derrière le défenseur passé. |
| Centre évalué 20 fois, jamais choisi ; aucune conduite le long de l'aile | **R146, R147** | Le centre s'évalue dans le dernier tiers sur l'aile et vaut ce que le moteur sait en faire (la remise de la tête) ; l'ailier peut conduire le long de la touche. |
| R113 force le tir faute de mieux (31 % des tirs) | **R148** | R113 n'est plus appliquée : le tir de loin naît de la comparaison des valeurs. |

**Hors lot** : la défense qui lit le même danger (R76, R117, R118, R121 gardent R34 : chantier 4 ; le point C, un seul presseur dans Π, est repris par R156 de `07-chantier-4-defense-collective.md`) ; la tête au but (R110 : « la tête au but n'existe pas ») ; les appels (chantier 6) ; les consignes `tempo`, `patience`, `centres`, `transition_*` (non lues, étape 4) ; la carte « précalculée par simulation » du chapitre 7 (voir À VALIDER B) ; l'estimation de la conduite (R44, inchangée).

## 1. Comportements réels reproduits

| N° | Comportement | Source, fiabilité | Règle |
|---|---|---|---|
| V1 | Le porteur compare ses options sur une seule échelle : la chance de marquer qui suit. | Chapitre 7 (« probabilité de marquer dans les secondes qui suivent ») ; modèles de valeur xT et VAEP (P10, fiche stat. 04 : **le principe est établi, aucune valeur lue**) | R140 |
| V2 | La qualité d'une occasion dépend de la clarté du passage et de la pression plus que de la distance seule. | Fiche 10 §3 et fiche 08 sujet 6 (Stats Perform, A20 : 8 % sous forte pression, 15 % sans) : **M** | R141 |
| V3 | Le tir hors surface est un choix de repli, rare et peu efficace (3,7 à 4,2 % de buts). | Fiche 06, S1, S2 : **F pour les chiffres, f pour les causes** | R140, R148 ; ancre de `menace.max` |
| V4 | Un receveur derrière la ligne, ou avec de l'espace devant lui, est une menace ; l'appel dans le dos est « un ballon gagnant » s'il n'est pas suivi. | Fiche 08 sujet 8 (A13, A5) : **F pour le principe, aucune mesure** | R142 |
| V5 | Les équipes surchargent un côté puis renversent vers le côté libre ; le bloc qui coulisse libère le côté opposé. | Fiche 08 sujet 5 (A10, A11), sujet 7 (A15) ; principe collectif 2 de Raphaël : **M** | R141, R142 (effet, pas règle) |
| V6 | Une majorité des passes ne va pas vers l'avant (passes en arrière : 30 à 37 %). | P6 (InStat), fiche stat. 04 : **f** (définition inconnue) | R140, R141 (signal) |
| V7 | « Dribbler, combiner ou attendre une meilleure supériorité » ; jamais « passer par défaut ». Le joueur sans ballon se démarque et la passe part quand la ligne s'ouvre. | Fiche 08 sujets 5 et 8 (A19, A13) : **M, qualitatif** | R144 |
| V8 | Le un contre un se tente face à un défenseur seul, sans couverture, avec de l'espace derrière ; sa réussite dépend de la vitesse relative, de l'angle, de la pression (40 % en un contre un, 47 à 52 % tous dribbles). | Fiche 06 (T1, T2, T4), fiche 08 sujet 5 (A16, A18, A19) : **M** | R145 |
| V9 | L'ailier large provoque, déborde, centre tôt ou en retrait si des partenaires attaquent la surface ; les latéraux resserrés n'arrivent pas à temps. | Fiche 08 sujet 7 (A15, A17, A24) : **F pour le comportement** | R146, R147 |

## 2. Les règles

**Notations.** Repère (u ; v) de l'équipe du porteur : u vers le but adverse, G = (L ; 0) centre du but adverse, L = 105. d(P) = |G − P|. Le porteur est P0. Le « but propre » est (0 ; 0). dc = `defense.distance_cadrage`. v_c(J) = `conduite.part_vitesse` × vitesse maximale de J (R7). Δ = `decision.periode` × 0,1 s. « Brut » : une somme de `ChanceDuTir` **sans** `bornerP`. Toutes les notes sont des nombres sans unité : des probabilités de but.

**La carte de fond.** B(P) = `valeur.plancher` + (`menace.max` − `valeur.plancher`) × borner01(1 − d(P) / `valeur.portee`)². La forme de R34 à une différence près : le plancher s'ajoute au lieu de borner (B = plancher + (max − plancher) × …², R34 = max(plancher ; max × …²)) ; la valeur du haut devient 0,0625 au lieu de 0,3, une probabilité. Badv(E) : la même formule avec la distance de E au but propre.

**L'échelle.** e = `menace.max` / `valeur.max` (0,2083 avec les valeurs de départ ; calculée, pas une valeur de réglage). Toute constante exprimée en « note » est multipliée par e quand R140 est allumée : `decision.bruit`, `decision.bruit_pression`, `decision.bonus_longueur`, `tir.bonus_role`, `tir.bonus_tirs_de_loin`, `centre.bonus_role`, `conduite.bonus_role`, `dribble.bonus_role`, `degagement.note`, `temporisation.usure`, `lecture.ecart_evident`, `lecture.bruit`. Le rapport entre une préférence et la valeur du meilleur lieu reste celui d'aujourd'hui (C3-9).

**La défense projetée Π(P, t)** (une seule fonction, lue par R141, R142, R143, R145, R146). C'est la photo du pas, modifiée ainsi :
1. Le joueur qui recevrait le ballon (le receveur, ou le porteur lui-même) est placé en P, vitesse nulle.
2. **Le presseur** sort sur le point de cadrage K_P = P + dc × (G − P) / d(P) :
   - si le porteur garde le ballon (temporisation, conduite, dribble, et le tir) : le **défenseur désigné en place** dans la photo, s'il existe ; réaction r = 0 ; vitesse de départ v0 = sa vitesse de la photo projetée sur la direction de K_P, bornée à 0 ;
   - sinon (passe, centre) : l'adversaire de champ dont le temps d'accès à K_P est le plus petit (le temps d'accès de 2.2f : `TempsDeReaction` puis course R7, départ arrêté ; à égalité, le plus petit numéro) ; r = sa réaction ; v0 = 0.
   Il avance en ligne droite vers K_P de course(r, v0, a, v_max, t), sans le dépasser.
3. **Le gardien adverse** avance vers sa cible « tenir » pour un ballon en P (R136 et R137 si allumées, sinon R68), de course(0, v0, a, v_max, t), v0 = sa vitesse projetée bornée à 0, ses valeurs de course étant celles de la Physique (R139 ou `gardien_provisoire`).
4. Tous les autres joueurs restent à leur position de la photo.
5. course(r, v0, a, v_max, t) : τ = max(0 ; t − r) ; τ1 = max(0 ; (v_max − v0) / a) ; si τ ≤ τ1 : v0 τ + a τ² / 2 ; sinon v0 τ1 + a τ1² / 2 + v_max (τ − τ1).
6. π(P, t) : la pression de R35 au point P, adversaires de champ à leur position de Π(P, t).

R140. **Une seule unité : la probabilité de but.** Allumée (elle exige R133 allumée ; sinon le match est refusé au chargement) :
1. **Le tir** : c = la plus grande somme **brute** de R134 (R134 éteinte : le seul candidat de R42 à v_max). Note du tir = c − (1 − c) × `valeur.plancher` + préférences × e. `bornerP` ne touche plus c dans la note : un tir sans chance vaut presque rien, au lieu de 0,05 (réponse au point 1 de la relecture du chantier 2 : on choisit **et** on note sur la somme brute ; la ligne `tir` garde `p_estime` = bornerP(c), sans changement).
2. **Les autres options** : note = p × Q(D, t_D) − w × (1 − p) × Qadv(E) + préférences × e + bruit × e, avec p, w, D, E de R36 à R47 (sauf ce que R141, R145 et R146 changent). Sans R141 : Q(D, t) = B(D) et Qadv(E) = Badv(E).
3. Le dégagement vaut `degagement.note` × e ; l'usure de la temporisation se compte × e.
- Éteinte : R36, R41 tels quels. **Sans source** : C3-1, C3-2, C3-8, C3-9.

R141. **La valeur d'un lieu lit la défense.** Allumée (sans effet sans R140), Q(P, t) = max(Qtir(P, t) ; Qcourse(P, t) ; B(P)), avec Qcourse = 0 si R142 est éteinte.
1. **Qtir(P, t)** = 0 si d(P) > `tir.distance_max`. Sinon, le receveur J en P, la plus grande somme **brute** de `ChanceDuTir`(Π(P, t), J, A, v) sur `menace.points_de_tir` candidats : h_A = 0, v = v_max de J, v_A réguliers de −(3,66 − `tir.marge_min`) à +(3,66 − `tir.marge_min`). Les attributs sont ceux de J (le receveur tire avec son pied et son attribut `tir`). C'est la fonction du chantier 2, rien d'autre (V2 : clarté, pression et gardien la font varier).
2. **t_D, le moment où le ballon est joué en D** :

   | Option | D | t_D |
   |---|---|---|
   | Passe au sol | la rencontre W (R104, `PassePrevue`) | temps du ballon jusqu'à W + `controle.delai` × 0,1 |
   | Passe lobée | D de R38 | d / `passe.lobee_vitesse` + `controle.delai` × 0,1 |
   | Conduite | D de R44 (ou R147) | `conduite.distance` / v_c(P0) |
   | Dribble | D de R47 | voir R145 |
   | Temporisation | la position de P0 | Δ |
   | Centre | voir R146 | voir R146 |

   Pour la passe au sol, E = W (au lieu de D) ; pour les autres, E de R36.
3. **La temporisation lit la pression qui vient** : p_t = bornerP(1 − `temporisation.perte_pression` × π(P0, Δ)). Le désigné qui arrive ferme la fenêtre : attendre coûte ce que coûte la pression dans une demi-seconde (V2 ; c'est la « fenêtre » que R113 décrivait).
- Éteinte : Q = B, p_t de R45. **Sans source** : C3-3 à C3-6, C3-17.

R142. **La course libre (espace devant, ligne de défense).** Allumée (sans effet sans R141), pour un lieu P et un temps t, J étant le joueur qui aurait le ballon en P :
1. e_G = (G − P) / d(P). Pour k = 1, 2, … tant que d(P) − k ≥ `course.distance_arret` : X_k = P + k × e_G (pas de 1 m, constante du calcul).
2. X_k est **libre** si, pour chaque adversaire de champ A (hors joueur exclu par R145), son temps pour atteindre X_k est **strictement** plus grand que t + k / v_c(J). Ce temps est celui de Π : réaction et vitesse de départ du presseur pour le presseur, temps d'accès de 2.2f pour les autres.
3. s = le plus grand k tel que X_1 à X_k sont libres (s = 0 si X_1 ne l'est pas). Si s ≥ 1 : Qcourse(P, t) = Qtir(X_s, t + s / v_c(J)) ; sinon 0.
4. Un receveur derrière la dernière ligne n'a personne entre lui et le but : s est grand et Qcourse est la chance d'un tir proche face au gardien qui se replace (Π : sa cible « tenir », R136 et R137 ; R138 n'y est pas lue). C'est la lecture de la ligne de défense (V4). Un receveur sur le côté faible a plus d'espace qu'un receveur dans le bloc (V5).
- Le gardien ne compte pas dans « libre » : son effet passe par Qtir. **Sans source** : C3-7.

R143. **La perte lue face à notre défense.** Allumée (sans effet sans R141) : Qadv(E) = max(Badv(E) ; QtirAdv(E)), où QtirAdv(E) est la Qtir de R141 vue par l'adversaire : son joueur de champ le plus proche de E y est placé, nos joueurs sont les défenseurs (Π au temps 0 : personne ne bouge), notre gardien garde. 0 si E est à plus de `tir.distance_max` de notre but. Perdre le ballon devant son but, axe ouvert, coûte la chance du tir qu'on offre.
- Éteinte : Qadv = Badv. **Sans source** : C3-10 (aucun surcoût de transition).

R144. **Attendre le démarquage.** Allumée (sans effet sans R141), la note de la temporisation devient :

  p_t × max(Q(P0, Δ) ; N*) − w × (1 − p_t) × Qadv(P0) − usure × e

1. **La photo avancée** Φ : chaque joueur, sauf P0 et le ballon, déplacé de sa vitesse de la photo × Δ (même direction, même vitesse) ; le gardien aussi.
2. N* = la plus haute note (R140, sans bruit, sans préférence) des passes au sol et lobées que P0 évaluerait sur Φ (R33 pour les partenaires vus, R37 pour le hors-jeu, les fermetures et la réception lues sur Φ). Aucune autre option n'y entre.
3. Un partenaire qui court vers une ligne qui s'ouvre fait monter N* au-dessus de la passe d'aujourd'hui : le porteur temporise, puis passe à sa décision suivante si la ligne s'est vraiment ouverte (V7). Un partenaire immobile donne N* au plus égal à la passe d'aujourd'hui multipliée par p_t : rien ne change.
4. Aucun tirage. Les notes de Φ ne sont écrites que dans les notes du porteur (détail « attente »).
- Éteinte : la note de R141. **Sans source** : C3-11.

R145. **Le dribble estimé comme il se résout.** Allumée (sans effet sans R140), pour l'adversaire X de R47 (conditions de R47 inchangées) :
1. p = 1 − `ChanceDuDuelAuSol.Estimer`(photo, P0, X).ChanceDuDefenseur : la formule de R83, la même que la Physique (V8 : attributs, angle, écart de vitesse). Plus de `dribble.reussite_base` ni de `dribble.poids_attributs` dans la note.
2. t_D = (|X − P0| + `dribble.distance_gagnee`) / v_c(P0) ; D de R47 ; E = P0.
3. Q(D, t_D) se calcule **sans X** (ni dans Π, ni dans R142) : X est éliminé (R84). Si X était le dernier défenseur, la course libre derrière lui donne la valeur du un contre un réussi ; s'il est couvert, le couvreur ferme la course et la valeur retombe au fond.
- Éteinte : R47. **Sans source** : C3-12.

R146. **Le centre sur une aile libre.** Allumée (sans effet sans R140) :
1. **Évalué** si |v(P0)| ≥ `centre.largeur_min` et L − u(P0) ≤ L / 3 (le dernier tiers) ; cette condition remplace u ≥ `centre.hauteur_min`. Z de R43 inchangé.
2. p = bornerP(`centre.reussite_base` + `centre.gain_partenaire` × np − `centre.perte_adversaire` × na − `passe.perte_pression` × pression de P0), un seul bornage : un centreur pressé centre moins bien (V9, « aile libre »).
3. **Ce que le moteur en fait** : le ballon arrive en Z, un partenaire le joue de la tête et le remet au sol au partenaire le plus proche (R109, R110, R86) ; la tête au but n'existe pas. Donc : J1 = le partenaire de champ le plus proche de Z à moins de `centre.rayon_zone` ; J2 = le partenaire de champ le plus proche de J1, autre que J1 et P0. t = |Z − P0| / `passe.lobee_vitesse` + |J2 − J1| / `passe.vitesse_estimee` + `controle.delai` × 0,1. Q_centre = Q(position de J2, t), J2 étant le tireur. Sans J1 ou sans J2 : Q_centre = B(Z).
4. Note = p × Q_centre − `decision.poids_risque` × (1 − p) × Qadv(Z) + s(centre) × `centre.bonus_role` × e.
- Éteinte : R43. **Sans source** : C3-13 à C3-15.

R147. **Conduire le long de l'aile.** Allumée : si |v(P0)| ≥ `centre.largeur_min`, une quatrième conduite (option `conduite_aile`) dans la direction (1 ; 0), parallèle à la touche, évaluée par R44 et notée comme les autres conduites ; écartée si D sort du terrain. Elle se place après `conduite_gauche` dans l'ordre de R32 (deux tirages de plus, à son rang). C'est le débordement de l'ailier qui « attaque l'espace derrière » (A24, A17).
- Éteinte : trois conduites. **Sans source** : C3-16. *Recouvrement* : le chantier 6 prévoit les débordements ; cette seule direction est prise ici parce que le centre de R146 en a besoin.

R148. **Plus de tir de repli.** Allumée (elle exige R140 et R141 allumées, sinon le match est refusé) : R113 n'est jamais appliquée. Le champ `repli` de la ligne `tir` vaut toujours « non ». Le tir de loin reste possible : il est choisi quand sa chance dépasse la valeur de garder, de passer et de conduire, c'est-à-dire quand l'espace se ferme et que la surface est encombrée (V3).
- Éteinte : R113 comme aujourd'hui. **Sans source** : aucune de plus que R140 à R142.

**Ordre dans `Evaluer`** : celui de R32, `conduite_aile` après `conduite_gauche`. Les notes de Φ (R144) se calculent dans l'option temporisation, après les autres. Les règles défensives qui lisent `ValeurDuLieu` (R76, R117, R118, R121) ne changent pas : la carte qu'elles lisent reste R34.

**R104 (anticipation)** lit les notes d'`Evaluer` : avec R140, ses deux seuils `lecture.ecart_evident` et `lecture.bruit` sont multipliés par e (ils étaient « deux fois `decision.bruit` »).

## 3. Données

| Nom dans `agents.json` | Valeur | Unité | Justification de la valeur de départ | Contrôle |
|---|---|---|---|---|
| `menace.max` | 0,0625 | probabilité | Avec la forme de R34 (plancher 0,005, portée 100 m), elle donne B = 0,040 à 22 m : la valeur de « continuer » à l'entrée de la surface égale la conversion d'un tir hors surface (3,7 à 4,2 %, fiche 06, F). Plus haute, le moteur ne tirerait jamais de loin ; plus basse, il tirerait dès que possible. Calcul de la spec (f), la règle d'indifférence est sans source (C3-1). | > `valeur.plancher` ; ≤ 1 |
| `menace.points_de_tir` | 3 | — | Le centre et les deux coins à ras de terre, à pleine vitesse : la valeur d'un lieu n'a pas besoin du choix fin de R134 (81 candidats) ; trois candidats coûtent 588 trajectoires par lieu (C3-6, SS) | ≥ 1 |
| `course.distance_arret` | 11 | m | La distance du point de réparation (Lois du jeu, loi 14) : repère géométrique. Qu'un joueur seul s'arrête là pour tirer est sans source (C3-7) | 0 à `tir.distance_max` |

Valeurs réemployées : `valeur.plancher`, `valeur.portee`, `valeur.max` (pour e seulement), `tir.distance_max`, `tir.marge_min`, `conduite.part_vitesse`, `conduite.distance`, `decision.periode`, `controle.delai`, `defense.distance_cadrage`, `pression.rayon`, `passe.lobee_vitesse`, `passe.vitesse_estimee`, `passe.perte_pression`, `centre.*`, `dribble.distance_gagnee`, `anticipation.reaction_*`, `deplacement.*`. Avec les valeurs de départ : B(11 m) = 0,0505 ; B(22 m) = 0,0400 ; B(45 m) = 0,0224 ; B(60 m) = 0,0142 ; B(100 m) = 0,005. **Aucun réglage tactique nouveau.** Tout est caché au joueur. `dribble.reussite_base` et `dribble.poids_attributs` restent chargés pour l'état éteint.

**Interrupteurs** (un par règle, éteints par défaut, clés `regles_allumees`) :

| Règle | Propriété | Clé | Éteinte | Exige |
|---|---|---|---|---|
| R140 | `AvecUniteDeBut` | `unite_de_but` | R36, R41 | R133 (refus sinon) |
| R141 | `AvecLieuQuiLitLaDefense` | `lieu_lit_la_defense` | Q = B, p_t de R45 | sans effet sans R140 |
| R142 | `AvecCourseLibre` | `course_libre` | Qcourse = 0 | sans effet sans R141 |
| R143 | `AvecPerteLue` | `perte_lue` | Qadv = Badv | sans effet sans R141 |
| R144 | `AvecAttenteDuDemarquage` | `attente_du_demarquage` | note de R141 | sans effet sans R141 |
| R145 | `AvecDribbleCommeLeDuel` | `dribble_comme_le_duel` | R47 | sans effet sans R140 |
| R146 | `AvecCentreAileLibre` | `centre_aile_libre` | R43 | sans effet sans R140 |
| R147 | `AvecConduiteLeLongDeLAile` | `conduite_le_long_de_l_aile` | trois conduites | — |
| R148 | `SansTirDeRepli` | `sans_tir_de_repli` | R113 | R140 et R141 (refus sinon) |

Option de match `--avec-valeur-du-jeu` (les neuf ; nom au choix de la Technique) ; **`./simu rejouer` accepte la même option**, et un test le vérifie.

**Notes du porteur** (`--notes-du-porteur`, hors journal) : pour chaque option, en plus de p et de la note, Q, t_D, la composante retenue (« tir », « course », « fond »), s (mètres de course libre), le numéro du presseur de Π, Qadv ; pour la temporisation, N* et le partenaire qui le donne. C'est ce que Raphaël lit pour comprendre un choix.

**Compteurs hors journal** (des signaux, jamais des cibles), sous « Valeur du jeu (R140 à R148) » :
- (a) options évaluées et choisies, par type, dont dribble, centre, `conduite_aile`, temporisation « par attente » (N* > Q) ;
- (b) passes vers l'avant (Δu > 3 m), latérales, vers l'arrière (Δu < −3 m) (la définition de l'audit) ; changements d'aile (|Δv| > 25 m) ; passes de 30 m et plus ; à comparer à V6 (30 à 37 % en arrière, définition inconnue) ;
- (c) tirs : hors surface (à comparer à 31,7 %, fiche 06), pris à la première décision (aujourd'hui 70 %), et composante de Q à la décision ;
- (d) dribbles tentés et réussis (à comparer à 17 à 19 tentatives par équipe et 40 à 52 % de réussite, fiche 06) ;
- (e) durée de calcul d'un match, avant et après (signal de coût, pas un critère de jeu).

## 4. Validation : situations et tests

Repère : l'équipe A attaque vers u = 105 ; positions en (u ; v) de A. Attributs 50 (vitesse 7 m/s, accélération 4 m/s²), crans 3, phase « attaque placée ». Les joueurs non cités sont hors de portée de vue et à plus de 15 m de tout point de la scène. Bruit maximal par option avec R140 (qualité de décision et sang-froid 50) : ± 0,00104 + 0,00052 × pression / 0,25. Gardiens B : taille 180, réflexes 50 ; chantiers 1 et 2 allumés. **Le programme `calculs/valeur_du_jeu.py` (écrit le 2026-12-21, jamais lancé) fait foi** ; les nombres sans `ChanceDuTir` sont faits à la main ci-dessous ; « programme » : à recopier de ses lignes « À REPORTER ». Si une scène ne montre pas ce qu'elle annonce, on change la scène, jamais le constat.

**S88 « ressortir par l'arrière » (R140, R141).** A6 porteur en (60 ; 0), à sa première décision. B8, désigné (cadrage), en (62,8 ; 0), court vers A6 à 3 m/s. B7 en (64 ; 5), B9 en (64 ; −5). A9 en (72 ; 0) marqué par B5 en (71 ; 0). A10 en (70 ; 10) avec B6 en (68,5 ; 9). A4 en (52 ; −4), seul. Gardien B en (96,66 ; 0) (sa cible R137 pour le ballon en A6). Tous figés sauf B8.
- Pression de A6 : 0,3. Dans Π(A6, 0,5 s), B8 atteint K = (62 ; 0) en 0,2 s (3 τ + 2 τ² = 0,8) : π = 0,5, p_t = 0,5.
- **A9 est hors-jeu** (B5 en 71 est l'avant-dernier adversaire) : pas de passe vers A9.
- Notes (R140 et R141, sans bruit) : **passe vers A4** p = 0,8363, Q = B(W), Qadv = Badv(W) : programme (0,01176 au point A4 ; W est un peu plus près du but) ; conduites à 45° p = 0,5404 (fD 0,616), Q = B = 0,02460 (course libre de 2 m, encore à plus de 35 m) : 0,00677 ; temporisation 0,5 × 0,02239 − 0,5 × 0,0142 = 0,00410 ; conduite vers le but (p 0,31) −0,00183 ; passe vers A10 (f = 1, B6 dans ses jambes ; pr_X lu à W, près de 0,9) : p ≈ 0,13, note négative : programme.
- **Ce qu'on voit** : A6 passe vers A4, en arrière, sur toute graine (écart d'environ 0,005 au-dessus de deux bruits maximaux à pression 0,3, 0,0033 ; le programme donne l'écart exact).
- `sans-regle` (tout éteint) : temporisation 0,0491, passe vers A4 0,0438, conduite 0,0332 : sans bruit il temporise ; avec le bruit (± 0,008), selon la graine.
- `unite-seule` (R140 sans R141) : la temporisation lit la pression d'aujourd'hui (0,3) : 0,01142 contre 0,01176 : écart sous le bruit, selon la graine. C'est la pression qui vient (R141, 3) qui fait ressortir.

**S89 « renverser vers l'aile libre » (R141, R142).** A7 porteur en (80 ; −22), `vision` 70 (portée 50 m : à 50, A11 à 46 m ne serait pas vu), B2 à 2,5 m devant lui en (82,5 ; −22), B3 en (84 ; −16), B6 en (78 ; −17) ; A8 en (84 ; −12) marqué par B4 en (85 ; −11) ; A11 en (80 ; 24), seul côté faible : son adversaire le plus proche est B5 en (92 ; 12), à 17 m ; gardien B en (103 ; 0). Tous figés sauf B2 (désigné, 2 m/s vers A7).
- **Ce qu'on voit** : A7 joue la passe lobée vers A11 (46 m). Le programme donne, pour A11, s, Qcourse et Q (au moins B(34,7 m) = 0,0295) ; la note du renversement doit dépasser celle de la passe vers A8, des conduites et de la temporisation.
- `cote-ouvert` : B2 retiré : A7 conduit vers le but (il n'a pas besoin de renverser).
- `sans-course` (R142 éteinte) : Q de A11 = B : le programme dit si le renversement reste choisi ; le constat attendu est qu'il ne l'est plus, ce qui montre que c'est l'espace du côté faible qui fait renverser (V5).

**S90 « attendre le démarquage » (R144 ; l'autre joueur bouge).** A10 porteur en (75 ; 5). A9 en (83 ; −2) court à 6 m/s vers les v négatifs. La passe vise D = (83 ; −6,91), devant sa course (R37), pas A9 : **B5 figé est posé par le programme sur la ligne A10 → D** (première part de sa longueur, de 0,50 à 0,95, où il est dans ses jambes, f = 1, et où, dans Φ, il ne ferme plus rien, f = 0 ; position : programme). Dans Φ (Δ = 0,5 s), A9 est en (83 ; −5) et D en (83 ; −10,91). B3 en (90 ; −8), B4 en (90 ; 4), gardien en (103 ; 0), figés. Aucun désigné.
- **Ce qu'on voit** : à la première décision (pas 2), A10 temporise, N* donné par A9 (détail « attente ») ; à la décision suivante (pas 7), la ligne est ouverte : PASSER vers A9.
- `sans-attente` (R144 éteinte) : au pas 2, A10 ne temporise pas pour A9 (il conduit ou passe ailleurs, selon les notes du programme).
- `immobile` : A9 ne court pas : N* reste sous la passe fermée d'aujourd'hui ; pas de temporisation « par attente ».

**S91 « dans le dos de la ligne » (R142).** A8 porteur en (65 ; 0), libre. Ligne B : B4 en (80,5 ; −4), B5 en (80,5 ; 6), qui reculent à 2 m/s. A9 en (80 ; 1), en jeu, court à 7 m/s vers le but. A6 en (62 ; −8), seul. Gardien B en (103 ; 0).
- **Ce qu'on voit** : A8 passe au sol dans la course de A9 (point de R37). La note de cette passe porte la composante « course » : à la main, B4 et B5 (temps d'accès de 2.2f, départ arrêté après 0,7 s de réaction) sont derrière A9 à la réception et ne le rejoignent pas avant le point d'arrêt à 11 m du but ; le programme donne s.
- `rapide` : B5 en (79 ; 1), vitesse 100 (9 m/s), 1 m derrière A9 : s petit, la passe perd sa composante « course » ; A8 joue autre chose (programme).
- `sans-course` (R142 éteinte) : la passe dans le dos ne vaut que B et Qtir à 25 m : le constat attendu est qu'elle n'est plus choisie.

**S92 « un contre un sans couverture » (R145, R142).** A7 porteur en (78 ; 24), attribut `dribble` 70, court à 5 m/s vers les u croissants. B2 en (79,8 ; 24), tacle 50, à l'arrêt : de face (a = +1), e = −1. Pdef = 0,5 + 0,6 × (0,5 − 0,7) + 0,15 − 0,10 = 0,43 : **p = 0,57**. Aucun autre adversaire de champ à moins de 12 m de D = (83,8 ; 24), aucun partenaire vu (la passe ne fait pas concurrence).
- **Ce qu'on voit** : A7 dribble B2 (geste DRIBBLER, adversaire 2). Q(D) porte la composante « course » (sans B2, personne ne ferme sa course vers le but).
- `couvert` : B3 en (83 ; 22), 3,8 m derrière B2 : sans B2, B3 ferme la course (s = 0) : Q(D) = B(32 m) = 0,0316 ; A7 ne dribble pas.
- `sans-regle` : R47 donne aussi 0,57 ici (coïncidence des valeurs) ; il dribble dans les deux variantes : l'ancienne note ne voit pas la couverture.
- Test exact : p de la note = 1 − la chance que la Physique tire au même pas (même photo, même fonction).

**S93 « aile libre, surface occupée » (R146, R147).** A7 porteur en (88 ; 28), adversaire le plus proche B2 en (80 ; 24), à 8,94 m, non désigné (variante `presse` : B2 désigné en (88 ; 26,5)). A9 en (97 ; 2), A10 en (96 ; −3) ; B4 en (98 ; 0), B5 en (97 ; −5) ; gardien en (103 ; 0). Z = (96 ; 0) ; J1 = A9 (2,24 m de Z) ; J2 = A10 (5,10 m de A9).
- **Ce qu'on voit** : A7 centre (geste CENTRER) ou conduit le long de l'aile (`conduite_aile`) puis centre ; le programme donne les deux notes et Q(A10).
- `seul` : A10 retiré : J2 n'existe pas (A7 exclu), Q_centre = B(Z) = 0,0526 (Z à 9 m) : pas de centre.
- `presse` : B2 à 1,5 m de A7 : p baisse de 0,2 × 0,625 = 0,125 : pas de centre.
- `sans-regle` : u = 88 ≥ 80, le centre est évalué, mais sa note (0,3 × p) perd contre la conduite.

**S94 « la fenêtre de tir » (R148).** La scène `s59` (A8 à 20 m, trois défenseurs dans le triangle), R140 à R148 allumées.
- `il-arrive` : B6, désigné, avancé en (91 ; 0), part de 6 m vers A8 à 4 m/s : Qtir(A8, 0,5 s) baisse (pression, contre) ; **A8 tire** à la première décision si c dépasse la valeur de garder ; le programme donne c et Q(A8, 0,5 s).
- `il-reste` : le même défenseur, non désigné, immobile : Q(A8, 0,5 s) ≈ Qtir d'aujourd'hui, et B(20 m) = 0,0418 ; A8 garde ou passe tant que c − 0,005 (1 − c) < p_t × Q.
- Dans les deux, la ligne `tir` porte `repli` « non ». `sans-regle` : R113, `repli` « oui » (S59).

**Tests de sens du développeur** :
1. Tout éteint : les empreintes en vigueur le jour du code (au 20/12 : `6adb.4c65.52ef` graine 42, `6902.564c.223a` graine 18 ; plus celles des chantiers 1 et 2 s'ils sont codés). S01 à S87 inchangées.
2. Chaque interrupteur allumé (avec ce qu'il exige) ne change que ce qu'il nomme ; R140 seule : les choix de S88 sans bruit sont ceux de `unite-seule`.
3. Ajouter un adversaire de champ ne fait jamais monter Q(P, t) ; t plus grand ne la fait jamais monter.
4. Q(P, t) ≥ B(P) ; note du tir ≤ c.
5. Plus d'adversaires dans le cône d'un lieu : Qtir ne monte pas (audit : « plus d'adversaires devant, moins de tirs »).
6. R145 : p = 1 − Pdef de R83, au bit près, sur 3 photos (de face, de côté, de dos).
7. R146 : centre évalué si et seulement si la condition de R146, 1 est vraie (4 cas aux bornes).
8. R148 : sur 20 graines, aucune ligne `tir` avec `repli` « oui ».
9. Deux photos identiques donnent la même décision ; les deux équipes, en miroir, font les mêmes choix.
10. Une constante « note » sans e (liste de « L'échelle ») fait échouer un test qui les relit toutes.

**Critères de fin** (audit, chantier 3) : interrupteurs éteints, empreintes d'avant ; S88 à S94 montrent leurs constats aux nombres du programme ; aucun fichier de test modifié pour masquer. Sur 20 graines, lot allumé (avec les chantiers 1 et 2 allumés), on relève les compteurs (a) à (e) à côté des repères des fiches 04 et 06 : **on les compare, on ne règle rien** ; un écart se note pour 2.6 avec le point sans source qu'il met en cause. R113 retirée : si les tirs montent, la cause est cherchée dans les notes du porteur (compteur (c)), jamais corrigée par une valeur. **Aucun nombre de buts, de tirs ou de passes n'est attendu.**

## 5. Ce que le joueur voit

Rien de nouveau dans l'éditeur, aucune vérité affichée. Les curseurs `risque_passe`, `longueur_passe`, `tir`, `centre`, `conduite`, `dribble` et la consigne `tirs_de_loin` agissent toujours, à la même place qu'avant dans la balance (l'échelle e). En visionneuse : des passes en arrière quand l'avant est fermé, des renversements vers l'aile libre, un porteur qui attend la course d'un partenaire, des ailiers qui provoquent un défenseur seul et centrent quand la surface est occupée, moins de tirs pris au premier contact. Aucune estimation n'est signée par le staff dans ce lot.

## 6. Ce que font les clubs adverses

Les mêmes règles, pour les deux équipes, sur la même photo, sans tirage de plus (sauf les deux de `conduite_aile`). La défense projetée est la même fonction pour tous : chaque porteur se trompe de la même façon (un seul presseur imaginé, les autres figés).

## 7. Trois exemples chiffrés

1. **Cas courant (S88)** : à 45 m du but, l'avant fermé, un défenseur qui arrive. Garder vaut 0,0041 parce que dans une demi-seconde la pression sera de 0,5 ; la passe en arrière vers A4 libre vaut environ 0,012 ; la seule passe vers l'avant (A10, A9 étant hors-jeu) est négative (programme). A6 ressort.
2. **Cas limite, l'autre bouge (S90)** : A9 court à 6 m/s. Aujourd'hui la ligne vers le point devant sa course passe dans les jambes de B5 (fermée) ; dans 0,5 s, elle passe hors de sa portée (ouverte ; distances : programme). A10 attend une décision, puis passe. Si A9 s'arrête, l'attente ne vaut plus rien et A10 joue autre chose.
3. **Le joueur se trompe** : il met `risque_passe` au cran 5 pour « jouer vers l'avant ». Dans S88, w = 0,5 : le coût de la perte est divisé par deux, la passe vers A10 (p ≈ 0,13) reste sous celle vers A4, qui monte d'environ 0,0015 (nombres exacts : programme, ligne « exemple 3 »). A6 ressort toujours : le cran 5 rend le porteur moins frileux, il n'ouvre pas une ligne fermée.

## 8. Cas limites

- Aucun désigné en place : pour une option où le porteur garde le ballon, personne ne bouge dans Π (seul le gardien).
- d(P) > `tir.distance_max` : Qtir = 0 ; Q = max(Qcourse ; B), Qcourse = 0 si X_s est encore au-delà.
- Pas de gardien adverse : `ChanceDuTir` sans arrêt (chantier 2, cas limites) ; Π ne le déplace pas.
- K_P hors du terrain : le presseur va vers K_P quand même (la photo projetée n'est qu'une estimation).
- d(P) ≤ `course.distance_arret` : aucun X_k, Qcourse = 0.
- c = 0 : note du tir = −`valeur.plancher`.
- Toutes les notes négatives : R49 prend la plus haute ; à égalité, l'ordre de R32.
- Partenaire hors-jeu dans Φ : il ne compte pas dans N*.
- R145 : X à 0 m (positions confondues) : a = 0 (R83) ; t_D = `dribble.distance_gagnee` / v_c.
- R146 : J2 = P0 exclu ; un seul partenaire dans la zone : pas de J2, Q_centre = B(Z).
- `menace.max` = `valeur.plancher` : B est plat ; refusé au chargement (contrôle « > »).

## 9. Hors périmètre

La défense qui lit le même danger (R76, R117, R118, R121 : chantier 4). La tête au but (R110) : sans elle, le centre ne vaut que la remise (voir À VALIDER D). Les appels en profondeur et le démarquage large (`Placement.SeDemarquer`, chantier 6) : R144 lit les courses qui existent, il n'en crée pas. Les consignes `tempo`, `patience`, `centres`, `transition_*` (étape 4). La valeur en deux temps (la passe du receveur après la passe). Le surcoût d'une perte en transition. L'estimation de la conduite (R44) contre ce que la Physique fait d'une conduite près d'un défenseur. La passe dans la course d'un appel (chapitre 7). La carte précalculée par simulation (À VALIDER B).

## 10. Points sans source et questions pour la Recherche

C3-1 indifférence « continuer = tir de loin » à 22 m (ancre de `menace.max`) ; C3-2 forme de R34 gardée ; C3-3 un seul presseur projeté, les autres figés ; C3-4 le presseur d'une passe = le premier arrivé (R126 choisit autrement) ; C3-5 modèle de course (réaction pour une passe, aucune pour le désigné et le gardien) ; C3-6 trois candidats de tir pour un lieu ; C3-7 course libre (vers le centre du but, pas de 1 m, arrêt à 11 m, vitesse de conduite constante, gardien hors du test) ; C3-8 tir raté = possession adverse au plancher ; C3-9 échelle e des préférences et du bruit ; C3-10 perte sans surcoût de transition ; C3-11 attente sur une photo avancée à vitesse constante, horizon Δ ; C3-12 X exclu après le dribble ; C3-13 J1 et J2 du centre ; C3-14 le dernier tiers comme zone du centre ; C3-15 la pression du centreur avec `passe.perte_pression` ; C3-16 conduite le long de l'aile dès 20 m de l'axe ; C3-17 receveur en W, t = vol + délai de contrôle.

**Pour `recherche-football`** (aucune valeur à combler de tête) :
- (i) Une table publiée de valeur par zone (menace attendue xT, valeur de possession EPV) en probabilité de but, lisible et sous licence vérifiée : comparer B (C3-1, C3-2) et préparer la carte « précalculée » du chapitre 7.
- (ii) L'horizon du chapitre 7 (« les secondes qui suivent ») : combien de secondes utilisent ces modèles.
- (iii) Quand un porteur joue en arrière ou garde le ballon : pression, lignes fermées, données de suivi (C3-11, V6).
- (iv) Réussite et fréquence des changements d'aile (passes latérales de plus de 25 m) ; distance du défenseur le plus proche du receveur.
- (v) Réussite d'un centre selon le nombre d'attaquants dans la surface ; part des centres en retrait (C3-13).
- (vi) Buts dans les 10 à 15 s après une récupération selon la zone (C3-10).
- (vii) Le choix dribbler contre passer selon la couverture (déjà non trouvé, fiches 06 et 08) (C3-12).

## À VALIDER PAR RAPHAËL

A. **L'unité « probabilité de but » pour tout**, tir compris, et la note du tir sur la chance brute (sans plancher de 0,05). *Proposition* : garder ; c'est la lecture directe du chapitre 7.
B. **La carte de fond B est une formule ancrée sur une source (4 % de buts hors surface à 22 m)**, pas encore la carte « précalculée par simulation » du chapitre 7. *Proposition* : B maintenant ; la carte mesurée sur nos propres matchs quand les chantiers 1 à 4 seront faits (sinon on mesurerait un faux football).
C. **La défense imaginée par le porteur : un seul défenseur sort, les autres restent** (c'est ce que fait notre défense aujourd'hui). *Proposition* : garder ; la revoir au chantier 4.
D. **Le centre ne vaut que la remise de la tête**, parce que la tête au but n'existe pas (R110) : il restera rare. *Proposition* : ajouter la tête au but au chantier 5 ou 6, puis rejouer S93.
E. **Les préférences tactiques et le bruit sont mis à l'échelle (× 0,21)** : chaque curseur garde le même poids relatif qu'aujourd'hui. *Proposition* : garder.
F. **La conduite le long de l'aile (R147)** est prise ici plutôt qu'au chantier 6. *Proposition* : garder, elle seule, pour que le centre ait sa situation réelle.
*Réponses provisoires de `design-technique` aux points A à G (2026-12-21, pour ne pas bloquer le code) : en tête de ce fichier, toutes « oui, la proposition ».*

G. **Ordre de travail** : (1) le programme de `design-technique` pour S88 à S94 ; (2) le code, R140 à R143 d'abord, puis R144 à R148 ; (3) ton regard sur S88, S90 et S92 en visionneuse ; (4) le lot de 20 graines avec les compteurs, chantiers 1 et 2 allumés, à comparer aux repères sans rien régler.
