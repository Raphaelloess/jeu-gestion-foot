# Chantier 1 : pressing sur la passe (R126 à R130)

> **RELECTURE TECHNIQUE — 2026-12-20** (`design-technique`, code lu dans `jeu/src/Match.Agents.Decision/` ; programme `calculs/pression_sur_la_passe.py`, **jamais lancé**, à lancer par le CEO)
>
> **VERDICT : codable**, avec les lectures ci-dessous. Les règles R126 à R130 ont tout ce qu'il faut : la photo porte déjà la frappe (`FrappeVue` : genre, passeur, `NumeroVise`, point visé, trajectoire), `ControleRatePar`, la vitesse des joueurs ; `RoulementDuBallon` se prête à `TrajectoireDepuis(d, w0)` (même boucle que `TrajectoirePrevue`, w0 donné).
>
> **Scènes corrigées dans cette relecture** (section 4) : S79 (nombres refaits à la main : W (42,3 ; 0), k_W 10, A4 k 7, A7 k 11, B10 à 8,4 m) ; `laterale` (B10 en (45 ; −8) rendait Σ4 vrai : déplacé en (45 ; 0) ; A7 calé en (39,5 ; 5,5)) ; `retrait` (A7 en (49 ; 2) n'était pas à temps : déplacé en (47,5 ; 1,5)) ; S80 (fin de la conduite sur un pas entier). Le constat principal de S79 (A7 désigné au pas 2, gardé, presse) tient à la main.
>
> **À PRÉCISER** (le code ne peut pas deviner ; lecture proposée entre parenthèses) :
> 1. R126.2, « une annonce n'est faite que si quelqu'un est trouvé » : une désignation encore en place sur le **passeur** n'est alors jamais effacée, et `CiblerLesDefenseursDesignes` ferait courir le désigné vers le passeur (il le retrouve par `NumeroDuPorteurVu`). *(Lecture : sans candidat, « plus de désignation » est annoncée si une désignation existe et qu'elle n'est pas sur R, comme aujourd'hui.)*
> 2. R126.5 et R102 : « presser » en vol, déclassé en « cadrer » par R102 (ni couvert ni dernier) : allure 1 (l'option) ou R124 (le motif, comme le code après la réception) ? *(Lecture : le motif après R102, comme le code.)*
> 3. R127.4, « Σ5 lève R102 pour ce pas » : lève-t-elle aussi la condition du tacle (R80 n'est appelé que si `CouvertOuDernier`) ? « Il engage même sans couverture » (C4) le laisse entendre. *(Lecture : `CouvertOuDernier` vaut vrai ce pas-là, cible et tacle.)* À confirmer par `design-tactique`.
> 4. R128 et le cas (e) : dans le code, le test « D de rang 1 » de `CasERelu` n'applique **déjà aucun** filtre au désigné (ni R119 ni R123). « R123 lui reste appliquée » y serait un changement. *(Lecture : R128 ne touche que `PeriodeDeR115` (ligne `EcartDeLaSortie(...) != '\0'` → `== 'p'`) et le test « garder » de R126 ; (e) ne change pas.)*
> 5. R129 : le rang 1 du code a deux seuils (`PeutEtreDeRang1`, copie qui se pose, et `Course ≤ rayon`) ; le rang 2 (porteur dans le rayon) en a un troisième. *(Lecture : la marge s'ajoute aux deux seuils du rang 1, pas au rang 2 ; le cache `_peutEtreDeRang1` doit distinguer « avec marge » et « sans ».)*
> 6. R120 en vol : `AngleDuPas` lit `PorteurPourLaDefense` (vide en vol) et `LesMenaces` lit le ballon de la photo. *(Lecture : les deux reçoivent R\* comme porteur et W comme ballon ; R exclu des menaces.)*
> 7. Σ4 : le passeur compte-t-il comme soutien ? Le texte dit « aucun partenaire de champ » : oui. Le programme le compte (dans `isolee`, il est à plus de 10 m).
> 8. R127.3 cite le cas (c) parmi ceux qui « gardent le même désigné » : (c) change toujours de désigné (il ne peut plus l'être). Sans effet, à retirer du texte.
> 9. Compteur (c) : « part à 2 m ou moins », comparée à « 63 % à pression nulle » (aucun adversaire à 4 m, `pression.rayon`) : ce ne sont pas les mêmes mesures. Le repère d'aujourd'hui est à relever avec la même mesure.
> 10. S79 : la frappe est forcée au pas 1 ; si R104 lit B6 au pas 1, un défenseur peut être « en anticipation » (non candidat). La scène doit le rendre impossible ou le dire (à lire sur la trame : aucun motif `anticipation`).
>
> **CONTRADICTIONS** : aucune avec le lot 2 (`03-…`) ni avec R57 (le filtre « avant le receveur » et `chasse.k_interception` = 1 ne désignent ni A4 ni A7 dans S79, estimation départ arrêté). R126.5 (« presser » à l'allure 1 en vol) diffère du code après la réception (R124 sur `pressing`) : voulu, pas une contradiction. Le point 4 ci-dessus en est une petite, avec le code.
>
> **Décisions que `tech-moteur-ia` peut prendre seul** : les lectures 1, 2, 5, 6 ; le nom de `TrajectoireDepuis` ; la façon de faire de R\* un `JoueurVu` (vitesse nulle, donc w_P = w_fuite = 0 dans R124 et R130) ; l'ordre R57/`Designer` du cas limite « chasseur désigné au premier pas » ; le nom de l'option de match. Les points 3, 4 (si R123 doit jouer en (e)), 8 et 9 reviennent à `design-tactique`.
>
> **AJOUTS AU MODÈLE DE DONNÉES** (`specs/modele-de-donnees.md`, 5.2 et 7) : le champ `Declenchement` de la désignation (vide, `ferme`, `presse` ; dans l'état et la photo, pas au journal) ; les domaines nouveaux `declenchement` (2 valeurs) et `designation` (1) ; les cinq clés de `regles_allumees`. Aucun motif nouveau.
>
> **Valeurs du lot 2** : les sept valeurs (`sortie.*`, `approche.*`, `ligne.intervalle_max`), absentes du tableau des valeurs de `01-etapes-1-2.md`, y sont ajoutées le même jour.

SOURCE : audit du moteur du 2026-12-20 (`memoire/audit-moteur-2026-12-20.md` : partie 1, problème 1 ; chaînes T et D ; S1 ; chantiers 1 et 4 ; essai « presser le receveur dès la frappe ») ; principes défensifs de Raphaël (`recherche/tactique/09-principes-de-raphael-defense.md` : collectifs 1 et 3, individuel 1) ; `recherche/tactique/08-comportements-defense-attaque.md` (sujet 1 : A2, A3, A4 ; sujet 4 : A3, A9) ; `recherche/tactique/02-comportements-defensifs.md` (question 3 : D3, D7, D10 ; question 1 : D4, D8) ; fiche 05 (engager sur une touche lourde) ; relecture du lot 2 par `chef-cto` (`memoire/seances/2026-12-20-verification-lot-2/chef-cto.md`, points 4 et 5) ; chapitre 7 du doc (« Duels et défense » ; « Pressing » : « quand un déclencheur est atteint, les joueurs désignés passent en état de pressing pour quelques secondes » ; « un contrôle imparfait ouvre une fenêtre au défenseur ») ; chapitre 6 (curseur `effort_pressing`, plan de pressing). Règles voisines : `01-etapes-1-2.md` (R57, R75, R76, R80, R98, R102, R104, R105, R106, R114, R115), `03-cycle-2-6-lot-2-declenchement-de-la-pression.md` (R119 à R125).

CE QUE LE JOUEUR CHERCHE À FAIRE : que ses joueurs ferment le receveur pendant que le ballon voyage, au lieu de réagir quand il l'a déjà. Sort celui qui peut arriver avant le premier contrôle, en laissant le moins d'espace derrière lui. Il presse quand la situation s'y prête (passe en retrait, receveur dos au jeu, isolé, ballon mal contrôlé), sinon il ferme sans se jeter.

Écrit le 2026-12-20 par `design-tactique`. Spécification seulement, rien n'est codé. **Aucun chiffre n'est visé** : les tirs, les buts et la pression mesurée sont des signaux.

## 0. Le défaut et ce que le lot change

| Défaut constaté (audit, code lu) | Règle | En une phrase |
|---|---|---|
| Pendant le vol d'une passe, `PorteurPourLaDefense` ne rend rien : personne n'est désigné, et la désignation naît à la réception, 0,2 s avant la première décision (chaîne T) | **R126** | Dès la frappe, un défenseur est désigné sur le receveur visé. Il va au point de cadrage de la rencontre W. C'est celui qui arrive avant le premier contrôle et qui laisse le moins d'espace derrière lui. |
| R76 choisit cadrer ou presser par une note de distance, sans lire la situation | **R127** | Sur un signal favorable il presse, sans signal il ferme. Une fois engagé, il reste engagé tant que le porteur et le désigné ne changent pas. |
| R119 change la sortie de main toutes les 0,5 s quand le sortant arrive (t_J tend vers 0) | **R128** | Le désigné en place n'est plus soumis au test de couverture de R119. R123 lui reste appliquée. |
| Allers-retours de désignation au seuil frôlé (81 allers-retours, classe « course ») | **R129** | Le désigné en place garde la sortie avec une marge de 1 m sur son rayon. |
| R124 presque sans effet : w_P compte toute la vitesse du porteur, même s'il vient vers le sortant | **R130** | Seule compte la composante de la vitesse du porteur qui l'éloigne du sortant. |

**Hors lot** : la passe lobée (W n'existe que pour une passe au sol), la passe au gardien (R75 ne désigne jamais sur le gardien), le pressing « par l'avant » des attaquants sur une passe en retrait, le plan de pressing du joueur (chapitre 6, étape 4), la valeur du jeu (chantier 3).

## 1. Comportements réels reproduits

| N° | Comportement | Source, fiabilité | Règle |
|---|---|---|---|
| C1 | Le défenseur qui voit la passe partir ferme le receveur pendant le vol. Il sort s'il peut arriver **pendant que le ballon voyage ou au contrôle**. Une sortie tardive est pire que pas de sortie. | Fiche 08, sujet 4 (A3, A9) ; audit S1 : **moyenne à forte**, aucune mesure | R126 |
| C2 | Le presseur n'est pas « le plus proche ». Il a l'accès, et le bloc se déplace derrière lui. Une sortie qui ouvre un trou est refusée. À plusieurs, « on n'a pas à courir aussi loin ». | Fiche 08, sujet 1 (A2, A3, A4) ; principes collectifs 1 et 3 (« protéger l'axe avant de récupérer », « déclencher depuis le joueur le mieux placé ») ; retour de Raphaël sur le lot 1 (« les centraux sortent trop tôt ») : **moyenne** | R126 (choix) |
| C3 | Les déclencheurs sont la passe en retrait, la passe lente dans les pieds, le receveur dos au jeu ou le corps fermé, le mauvais contrôle et le joueur isolé sans soutien. **Pas de pressing permanent.** | D7, D3, D10 (fiche 02, question 3) ; A8 (fiche 08, sujet 3) ; principe collectif 3 : **moyenne** (cinq sources concordantes, aucune mesure) | R127 |
| C4 | On engage sur une touche lourde, même sans couverture. | Fiche 05 (« engager si le ballon s'éloigne du pied, si un partenaire couvre, ou en dernier défenseur ») ; chapitre 7 : **moyenne** | R127 (Σ5) |
| C5 | Le presseur déclenché reste en pressing « quelques secondes ». L'hésitation entre sortir et tenir laisse l'attaquant recevoir. | Chapitre 7 (« Pressing ») ; A9 : **moyenne** | R127 (engagement), R128, R129 |
| C6 | Cadrer sans se jeter : on ralentit en approchant, mais on ne lâche pas un porteur qui file. | G2 ; A9 ; principe individuel 1 : **moyenne** | R130 |

## 2. Les règles

**Notations.** E est l'équipe qui défend, dans son repère (u ; v) : u vers son but, G = (0 ; 0). dc = `defense.distance_cadrage`. « Pas joué » = photo.Pas + 1. « Mesure de R115 » : celle en vigueur, qui donne k_J (t_J = k_J × 0,1 s), la course d_J et le point M_J. RayonDeSortie(J) : celui de R75, qui dépend de `effort_pressing`. PeutEtreDesigne(J) : le test de R75. Il exclut déjà le chasseur de R57 et le joueur « en anticipation » de R105.

**La passe attendue (lue sur la photo, sans mémoire).** Elle existe pour E si toutes ces conditions sont vraies :
1. le ballon est « libre » ;
2. la frappe de la photo est une passe (`Genre` « passe ») au sol (`Trajectoire` « sol »), vers un receveur nommé R (`NumeroVise`) ;
3. le passeur est de l'autre équipe, et R est un joueur de champ de cette équipe, présent ;
4. `ControleRatePar` est vide, pas de remise à jouer, vitesse du ballon > 0.

On en tire :
- e, la direction du ballon (sa vitesse dans la photo), et w_B, sa vitesse ; D, le point visé de la frappe ; d, la projection de D − B sur e (si d ≤ 0 : jusqu'à l'arrêt) ;
- **la trajectoire depuis l'état réel** : la boucle de `TrajectoirePrevue`, avec w0 = w_B au lieu de `VitesseDeFrappe` (nouvelle méthode, par exemple `TrajectoireDepuis(d, w0)`) ;
- **W** = `LaLigneDePasse.Rencontre` sur cette trajectoire, R pris à sa position de la photo (départ arrêté, sans réaction, comme aujourd'hui) ;
- **k_W** : le k du point Q_k retenu, ou plafond(TempsDArrivee / 0,1) pour l'arrivée. On le compte en pas depuis la photo ;
- **R\*** : R placé en W, à vitesse nulle (le « porteur attendu ») ;
- **K\*** : le point de cadrage de R\* : `PointDeCadrageDuPas` sur W, donc K_a si R120 est allumée (R120 lit alors R\* comme porteur et W comme ballon), sinon K.

W, k_W et R\* sont recalculés à chaque pas : le receveur qui vient au ballon (2.2h) déplace W. `PorteurPourLaDefense` ne change pas, et les règles qui le lisent ne jouent pas pendant le vol, comme aujourd'hui.

R126. **Désigné dès la frappe (pressing sur la passe).** À chaque pas où la passe attendue existe pour E :
1. **Candidats** : les J de E tels que PeutEtreDesigne(J), mesurés par R115 sur R\* (point K\*). Un candidat est **retenu** s'il remplit trois conditions :
   - **(i) à temps** : k_J ≤ k_W + `controle.delai`. Il est au point au plus tard à la première décision du receveur (chaîne T) ;
   - **(ii) à portée** : d_J ≤ RayonDeSortie(J). `effort_pressing` garde donc son effet ;
   - **(iii)** il n'est pas écarté par R123 ou R119 si elles sont allumées (`EcartDeLaSortie` avec R\* comme porteur et M_J = K\*).
2. **Le choix : la position la plus efficace, pas le plus proche.**
   - G1 : les candidats retenus **non dépassés** par W, c'est-à-dire u_J ≤ u(W) + `compensation.marge` (définition de R106). Si G1 n'est pas vide, on prend le **plus haut**, celui de plus grand u_J. Il sort de la ligne la plus proche du receveur, et les lignes derrière lui restent entières (C2). À égalité : le plus petit k_J, puis le plus petit numéro.
   - Si G1 est vide : G2, les dépassés qui reviennent (D4, « double press »). On prend le plus petit k_J, puis la plus petite course, puis le plus petit numéro.
   - Personne : aucune désignation. Le choix est refait au pas suivant, et une annonce n'est faite que si quelqu'un est trouvé.
3. **Garder (stabilité).** Une désignation D est en place pour le même R. D reste désigné, sans annonce, **sauf** dans deux cas :
   - (c) D ne peut plus être désigné ;
   - D ne remplit plus (i), (ii) ou R123, **et** un autre candidat est retenu.

   Il est alors remplacé par un choix parmi les autres. Sans R128, (iii) lui est appliquée en entier (R119 comprise). Un autre R, ou une désignation sur le passeur, déclenche un nouveau choix : c'est le cas (b).
4. **Option** : celle de R127 si R127 est allumée. Sinon « cadrer ». Pas de partenaire X.
5. **Cible à chaque pas** (`CiblerLesDefenseursDesignes`) : pendant le vol, le porteur de la désignation est **R\***. Cela vaut aussi partout où le code relit la cible du désigné (R79, R121, R118, R125, les compteurs). Pour « cadrer » comme pour « presser », la cible est **K\***. En vol, « presser » ne vise pas W, pour ne pas disputer le ballon au chasseur de R57. L'allure dépend de l'option :
   - « cadrer » : R124 si elle est allumée et hors zone, sinon 1 ;
   - « presser » : allure 1.

   R98 (zone de danger) et R102 jouent comme aujourd'hui sur R\*. **Aucun tacle en vol** (R114 ; `TacleSelonR80` exige un porteur).
6. **À la réception**, R est porteur, avec le même numéro : ni (a) ni (b). La désignation continue avec son option, et les cas (c), (e), (d) jouent comme avant. Le compte de la période part de la dernière annonce.
- *Ce qui ne change pas* : R57, R104 et R105. Le chasseur et l'anticipateur ne sont pas candidats. L'un coupe, l'autre ferme le receveur.
- **Sans source** : C1-1 (délai = `controle.delai`), C1-2 (ordre « le plus haut d'abord »), C1-3 (cible K\* même pour « presser »), C1-4 (lecture exacte du receveur visé après la frappe).
- **Renvoi (2026-12-22)** : R199 (`14-lot-fermer-le-tireur.md`), allumée, remplace le choix du point 2 quand W est à 24,5 m ou moins de la ligne de but : le premier arrivé sort, même s'il n'est pas à temps.

R127. **Presser sur un signal, sinon fermer (déclencheurs).** Elle concerne seulement une désignation faite par R126 et ses suites sur le même porteur avec le même désigné. Ce lien est porté par un champ nouveau de la désignation, `Declenchement` : vide, « ferme » ou « presse ». Ce champ n'est pas écrit au journal et reste vide si R127 est éteinte. Elle ne joue pas pour une désignation faite en zone de danger avec h = 1 : R98 garde « cadrer ».

Les **signaux**, lus sur la photo du pas :
- **Σ1, passe lente** (D7, « passe lente dans les pieds ») : k_D ≤ k_W. Le désigné est au point au plus tard au contact : la passe est lente pour lui. Ce signal n'a pas de seuil propre.
- **Σ2, réception dos au jeu** (D7 ; A9, « l'empêcher de se retourner »). Le moteur n'a pas d'orientation du corps (lot 2). On prend donc la proxy « il fait face au ballon qu'il vient chercher » : le signal est vrai si les deux conditions suivantes le sont :
  - l'angle entre e et (G − W) est au plus `declenchement.demi_angle` : le ballon va vers le but que R attaque ;
  - la vitesse de R dans la photo, projetée sur e, est ≤ 0 : il ne court pas dans le sens du ballon.
- **Σ3, passe vers l'arrière** (D7, « passe en retrait » ; principe collectif 3) : l'angle entre e et (W − G) est au plus `declenchement.demi_angle`.
- **Σ4, receveur isolé** (D7, « isolé sans soutien » ; A8) : aucun partenaire de champ de R n'est à `declenchement.rayon_soutien` ou moins de W (de P après la réception).
- **Σ5, mauvais contrôle** (D3, D10, D7, fiche 05, chapitre 7) : le ballon est « libre » et `ControleRatePar` = le porteur de la désignation.

Ce que fait la règle :
1. **Au choix de R126** : l'option est « presser » (drapeau « presse ») si Σ1, Σ2, Σ3 ou Σ4 est vrai, sinon « cadrer » (drapeau « ferme »).
2. **À chaque pas suivant**, avec le même porteur et le même désigné : si le drapeau vaut « ferme » et qu'un signal lisible est vrai, une annonce passe à « presser », avec le même désigné. Pendant le vol, Σ1 à Σ4 sont lisibles ; après la réception, Σ4 (sur P) et Σ5. Ce n'est pas un changement de désigné. **Jamais de retour** de « presse » à « ferme » : c'est l'engagement de C5. Le seul renoncement est celui de R102 (sans couverture, il retarde), qui est lu à chaque pas.
3. **À une désignation (c), (e) ou (d) qui garde le même désigné sur le même porteur**, l'option et le drapeau sont recopiés : R76 ne les recalcule pas. Avec un autre désigné, le drapeau est vide et R76 joue comme aujourd'hui.
4. **Σ5 lève R102 pour ce pas** : sur une touche lourde, il engage même sans couverture (C4).
- **Sans source** : C1-5 (`demi_angle`), C1-6 (`rayon_soutien`), C1-7 (la proxy de Σ2), C1-8 (« un signal suffit »), C1-9 (pas de retour à « ferme »).

R128. **Le sortant engagé ne se retire pas sans raison (retouche de R119).** Une désignation D est en place pour le même porteur. À une désignation de période (d), au test « D de rang 1 » du cas (e) et au test « garder » de R126, **R119 n'est pas appliquée à D**. R123 (la profondeur) lui reste appliquée : un porteur qui l'entraîne trop loin le fait revenir (A9, « l'intention de revenir »). Le test de couverture de R119 vaut pour **décider de sortir**, pas pour rappeler un sortant qui arrive. Dans le code, la ligne qui compte tout écart de D dans `PeriodeDeR115` ne compte plus que l'écart « p ».
- *Le défaut corrigé* : au contact, t_D tend vers 0. Aucun couvreur n'atteint son point en un temps nul, donc D est écarté, et le suivant aussi quand il arrive. La sortie change de main toutes les 0,5 s (relecture CTO, point 4).
- **Sans source** : C1-10 (le test de couverture limité au moment de sortir).
- **Renvoi (2026-12-21)** : R161 (`08-lot-de-corrections-du-diagnostic.md`) étend R128 : allumée, le rang du désigné en place n'est plus lu aux cas (d) et (e) ; il ne perd la sortie que pour (c), dépassé, R123, ou un partenaire de rang 1 qui arrive au moins 5 pas plus tôt.

R129. **Marge de maintien (hystérésis de la désignation).** Pour le désigné D en place sur le même porteur, et pour lui seul, le rang 1 de R115 et la condition (ii) de R126 se lisent avec d_D ≤ RayonDeSortie(D) + `designation.marge_maintien`. Cela vaut dans `CasERelu`, `PeriodeDeR115`, `ChoixDeR115` (quand `enPlace` = D) et le test « garder » de R126. Les autres candidats gardent le rayon nu. Un challenger ne prend la sortie que si D est vraiment hors de portée.
- **Sans source** : C1-11 (la valeur et la forme de la marge).

R130. **Seule la fuite compte (retouche de R124).** Dans R124, w_P devient :

  **w_fuite = max(0 ; V_P · (P − J) / |P − J|)**

  Ici P est la position du porteur, V_P sa vitesse dans la photo et J le sortant ; w_fuite vaut 0 si |P − J| = 0. Un porteur qui vient vers le sortant ne le fait plus courir plus vite (C6). Un porteur qui file le tient toujours.
- Sans effet si R124 est éteinte. **Sans source** : C1-12 (la projection sur la direction sortant–porteur).

**Ordre dans `Designer`.** On regarde d'abord s'il y a un porteur (rien ne change). S'il n'y en a pas et que R126 est allumée, on lit la passe attendue (R126, puis R127, avec les filtres R123, R119, R128 et R129). Sinon, « plus de désignation », comme aujourd'hui.

## 3. Données

| Nom dans `agents.json` | Valeur | Unité | Justification de la valeur de départ | Contrôle au chargement |
|---|---|---|---|---|
| `declenchement.demi_angle` | 45 | degrés | Partage les directions en quatre quarts égaux (avant, arrière, deux côtés), comme le classement des passes de l'audit. Ce n'est pas une valeur réglée. | entre 0 et 90 |
| `declenchement.rayon_soutien` | 10 | mètres | Largeur du bloc mesurée (42,4 m) divisée par 4 joueurs, soit 10,6 m : un partenaire plus loin n'est pas un voisin. | > 0 |
| `designation.marge_maintien` | 1 | mètres | Plus que la course d'un pas à vitesse maximale (7 m/s × 0,1 s = 0,7 m à attributs 50) : une variation d'un seul pas ne fait plus basculer le choix. | ≥ 0 ; 0 = R129 sans effet |

Valeurs réemployées : `controle.delai` (2 pas), `compensation.marge` (1 m), `defense.distance_cadrage` (2 m), `defense.rayon_sortie`, `defense.part_sortie`, `approche.*`. Tout est caché au joueur. **Aucun réglage tactique nouveau.**

**Interrupteurs** (un par règle, éteints par défaut, propriétés de `DecisionDesJoueurs` et `MoteurAgents`, clés `regles_allumees`) :

| Règle | Propriété | Clé | Éteinte |
|---|---|---|---|
| R126 | `AvecPressionSurLaPasse` | `pression_sur_la_passe` | Personne n'est désigné pendant le vol |
| R127 | `AvecDeclencheurs` | `declencheurs_de_pression` | Option « cadrer » en vol, puis R76. Sans effet sans R126 |
| R128 | `AvecSortantEngage` | `sortant_engage` | R119 s'applique aussi au désigné en place |
| R129 | `AvecMargeDeMaintien` | `marge_de_maintien` | Rayon nu pour tous |
| R130 | `AvecFuiteSeule` | `fuite_seule` | w_P = toute la vitesse du porteur. Sans effet sans R124 |

Option de match `--avec-pression-sur-la-passe` (les cinq ; nom au choix de la Technique). **`./simu rejouer` accepte la même option** (règle du 20/12 : un outil de jugement doit voir ce qu'il juge), et un test le vérifie.

**Compteurs hors journal** (des signaux, jamais des cibles), sous « Pressing sur la passe (R126 à R130) » :
- (a) les passes au sol adverses, dont celles qui ont eu un désigné en vol ;
- (b) les désignations en vol, par signal (Σ1 à Σ4, plusieurs possibles) et sans signal ; les passages de « ferme » à « presse » par Σ4 et par Σ5 après la réception ;
- (c) **à la première décision du receveur** : la distance de l'adversaire le plus proche (répartition), et la part de cette distance à 2 m ou moins (aujourd'hui : 63 % à pression nulle, médiane 4,3 m) ;
- (d) les changements de désigné pendant un vol, par cause : (c), « plus à temps » ;
- (e) les allers-retours (compteur (f) de R115) et les changements de main « faute de couverture » du désigné en place (compteur nouveau, 0 avec R128) ;
- (f) la vitesse du sortant à 4 m du porteur (compteur (h) du lot 2), avec R130.

## 4. Validation : situations et tests

Même repère que le lot 2 : A défend le but en u = 0 et B attaque vers u = 0. Attributs 50, soit 7 m/s, 4 m/s² et 6 m/s² de freinage. Gardien A1 figé en (1 ; 0). Crans 3. Les nombres sont estimés à la main (départ arrêté, t = √(2x / a), sans le surcroît de démarrage). **Le programme `calculs/pression_sur_la_passe.py` (à écrire par `design-technique`) fait foi.** Si une scène ne montre pas ce qu'elle annonce, on change la scène, jamais le constat.

**S79 « passe de 15 m dans l'axe » (R126, R127).** Au pas 1, B6 en (55 ; 0) PASSE au sol vers (40 ; 0), partenaire 9, erreur nulle, puis il est figé. B9 est **libre** en (40 ; 0) : il vient au ballon, c'est l'autre joueur qui bouge. B10 est figé en (45 ; −8), à 8,4 m de W : c'est un soutien. A4 (ligne) est libre en (39,5 ; 0,5) et A7 (milieu) libre en (42 ; 1,5). Durée 40 pas.
- Estimation (refaite à la main pas par pas par `design-technique` le 2026-12-20, photo du pas 2, ballon en Q_1, B9 encore arrêté ; le programme fait foi) : le ballon part à environ 13,7 m/s. W est vers (42,3 ; 0), k_W = 10, donc K\* vers (40,3 ; 0). Les deux sont à temps (limite k ≤ 12) : A4 avec environ 0,95 m et k = 7, A7 avec environ 2,26 m et k = 11. Les deux sont du groupe G1. Σ1 est faux pour A7 (11 > 10). *(Avant la relecture : 13,6 m/s, W (43 ; 0), K\* (41 ; 0), A4 1,58 m k 9, A7 1,80 m k 10, B10 à 8,2 m : le W de 43 était arrondi d'un pas.)*
- **Ce qu'on voit** : dès le pas 2, **A7 est désigné** (u = 42 contre 39,5), alors que **A4 arrivait le premier** : le central tient sa place. Σ2 est vrai (passe vers le but, B9 vient au ballon), donc l'option est « presser », motif `pressing`, allure 1. A7 ne change pas de toute la durée du vol (compteur (d) = 0), alors que W bouge. À la réception, A7 presse B9. Il est couvert par A4, côté but à moins de 8 m, donc R80 peut jouer.
- `sans-regle` (R126 et R127 éteintes) : personne ne va vers B9 pendant le vol (motifs de placement). À la réception, R115 fait sortir le premier arrivé, probablement A4, le central.
- `laterale` : la passe part de (43 ; 16) vers (43 ; 2), B9 libre en (43 ; 2), A4 en (39,5 ; 0,5), **B10 figé en (45 ; 0)** en soutien, **A7 en (39,5 ; 5,5)** (calage proposé par la relecture, à confirmer par le programme, qui liste les calages possibles). Aucun signal : A7, désigné, **cadre** (motif `cadrage`). Avec R124 allumée, il ralentit. À la première décision de B9, il est au point de cadrage et ne tacle pas. *(Relecture du 2026-12-20 : avec B10 en (45 ; −8), B10 est à environ 12,6 m de W (43 ; 4,5) : Σ4 était vrai et A7 pressait. Et Σ1 peut devenir vrai en cours de vol si A7 arrive plus vite que sa mesure départ arrêté : le programme le contrôle à chaque pas, avec et sans R124.)*
- `isolee` : comme `laterale`, sans B10. Σ4 est vrai (le seul partenaire, le passeur B6, est à plus de 10 m de W), donc A7 presse.
- `retrait` : B6 en (40 ; 0) passe vers (52 ; 0), B9 libre en (52 ; 0), et **A7 est en (47,5 ; 1,5)**. A4 et B10 comme dans S79. Σ3 est vrai, donc A7 presse. Le programme donne W (à la main : vers (49,9 ; 0), k_W = 8, K\* vers (47,9 ; 0), A7 à 1,55 m, k = 9). *(Relecture du 2026-12-20 : avec A7 en (49 ; 2), sa course jusqu'à K\* fait 2,28 m, k = 11 > k_W + 2 = 10 : il n'était pas à temps, personne n'était désigné en vol.)*
- `loin` : A7 en (47 ; 6) et A4 en (34 ; 0). Personne n'est à temps, donc **aucun désigné en vol**. À la réception, R115 joue comme aujourd'hui. On reproduit ici « une sortie tardive est pire que pas de sortie ».
- `loin-cran-5` : `loin` avec `effort_pressing` au cran 5. Le rayon passe à 12 m, mais personne n'est à temps : **toujours personne en vol**.

**S80 « le porteur vient vers le sortant » (R124 et R130).** A3 est désigné en (28 ; 0), seul défenseur de champ. B8 conduit de (40 ; 0) à (31 ; 0) à 3 m/s, des pas 1 à 31 *(relecture : « vers (30 ; 0) » ne tombait pas sur un pas entier, 10 m à 0,3 m par pas)*. À 2 m de son point :
- avec R124 seule, le plafond vaut 2/6 + 3/7 = 0,76, soit **5,33 m/s** ;
- avec R130, w_fuite = 0, le plafond vaut 0,33, soit **2,33 m/s**.

Variante `il-fuit` : c'est `s77-il-fuit` avec R130. A3 ne décroche pas : la distance au porteur ne grandit pas pendant la conduite.

**Variantes `-engage` de `s76-sans-regle`, `s76-il-avance` et `s78-conduite` (R128).** Elles reprennent les mêmes scènes avec R128. Avec R128, le sortant garde la sortie jusqu'à la fin de la scène, et le compteur « changements de main faute de couverture » vaut 0. Sans R128, il change toutes les 5 pas, comme aujourd'hui (constat de `tech-moteur-ia` du 16/12).

**Tests de sens du développeur** :
1. Tout éteint : `6adb.4c65.52ef` (graine 42), `6902.564c.223a` (graine 18). Lot 1 allumé : `abde.a9d4.c182` et `fdfb.dd82.ccba`. Lots 1 et 2 allumés : `5f2f.eb47.40a2` et `8051.0da9.2d2b`. S01 à S78 sont inchangées.
2. Sur la photo qui suit la frappe, un désigné existe, et `NumeroDuPorteurVu` = R (audit, test a).
3. Un candidat qui n'est pas à temps n'est jamais désigné en vol, quel que soit `effort_pressing`.
4. Entre deux candidats à temps de G1, c'est le plus haut qui est pris, même s'il arrive second (S79).
5. Un candidat de G2 n'est pris que si G1 est vide.
6. Chaque signal, Σ1 à Σ5, change l'option par un seul changement de la photo (cinq tests). Sans signal, l'option est « cadrer ».
7. Le drapeau « presse » tient jusqu'à la réception et après une désignation de période qui garde le désigné. Si le désigné change, c'est R76.
8. R128 : aucun écart de type « c » du désigné en place (variantes `-engage`).
9. R129 : avec d_D = rayon + 0,5 m, D est gardé ; avec rayon + 1,5 m et un autre de rang 1, D est remplacé. Avec une marge de 0, on retrouve R129 éteinte.
10. R130 : avec un porteur latéral par rapport au sortant, w_fuite = 0. Avec une fuite dans l'axe sortant–porteur, on retrouve R124.
11. Aucun tacle en vol. Le chasseur de R57 et l'anticipateur de R105 ne sont jamais désignés en vol.
12. Deux photos identiques donnent la même décision. Les deux équipes, en miroir, font les mêmes choix.

**Critères de fin** (audit, chantier 1) : interrupteurs éteints, on retrouve les empreintes d'avant ; S79 à S80 et les variantes `-engage` montrent leurs constats aux nombres du programme ; aucun fichier de test n'est modifié pour masquer quoi que ce soit. Sur 20 graines, lot allumé, on relève deux choses : la répartition de la pression à la première décision du receveur (compteur (c)), sans seuil ; et des allers-retours (compteur (e)) qui ne dépassent pas leur niveau d'aujourd'hui. **Aucun nombre de tirs ou de buts n'est attendu.** L'essai de l'audit (tirs divisés par 1,8, passes 1 696, interceptions 250) dit seulement dans quel sens les choses peuvent aller.

## 5. Ce que le joueur voit

Rien de nouveau dans l'éditeur, aucune vérité affichée. `effort_pressing` règle toujours jusqu'où un joueur va. Il ne fait pas sortir un joueur qui ne peut pas arriver avant le contrôle (S79 `loin-cran-5`). En visionneuse, un rond se détache pendant le vol, en `pressing` ou en `cadrage`.

## 6. Ce que font les clubs adverses

La même règle, pour les deux équipes, sur la même photo, sans tirage. Le receveur visé est lu de la frappe par les deux camps : c'est le point sans source C1-4.

## 7. Trois exemples chiffrés

1. **Cas courant, et l'autre bouge (S79)** : B9 vient au ballon, donc W recule avec lui. A7, le plus haut à temps, est désigné au pas 2 et le reste jusqu'au contact. Dos au jeu : il presse. A4, plus proche, garde la ligne.
2. **Cas limite (S80)** : un porteur qui fonce à 3 m/s sur le sortant. Avant R130, le sortant arrivait à 5,33 m/s au plus, à 2 m de son point. Avec R130, c'est 2,33 m/s au plus.
3. **Le joueur se trompe (S79 `loin-cran-5`)** : il met `effort_pressing` au cran 5 pour « presser chaque passe ». Ses milieux à 7 m ne sortent toujours pas pendant le vol : ils ne peuvent pas arriver avant le contrôle. Le cran 5 ne joue qu'après la réception.

## 8. Cas limites

- Passe interceptée, contrée, sortie, hors-jeu signalé : la frappe disparaît, donc plus de désignation (comme aujourd'hui), ou un nouveau porteur.
- Ballon arrêté avant le receveur (w_B = 0) : il n'y a plus de passe attendue. R57 « ballon libre » joue.
- W à dc ou moins de G : K\* = G.
- Le chasseur de R57 est désigné au premier pas du vol, avant que son motif soit dans la photo : il y a un changement (c), compté en (d). Si R57 se calcule avant `Designer` dans le même pas, la Technique l'exclut directement.
- R est en position de hors-jeu : désigné quand même (le défenseur ne connaît pas le drapeau).
- `demi_angle` = 0 : Σ2 et Σ3 ne sont vrais que pour une passe exactement dans l'axe. Avec 90, toute passe non latérale est « avant » ou « arrière ».

## 9. Hors périmètre

La passe lobée et la passe au gardien (voir À VALIDER). Le plan de pressing du joueur, ses « quatre déclencheurs » et les cibles (chapitre 6, étape 4). Le contre-pressing. La zone de danger, R97 à R101, qui ne change pas. Le coulissement du bloc (lot 3). La valeur du jeu (chantier 3).

## 10. Points sans source et questions pour la Recherche

C1-1 Délai « première décision » ; C1-2 ordre « le plus haut d'abord » ; C1-3 cible K\* en pressing ; C1-4 receveur lu parfaitement ; C1-5 45° ; C1-6 10 m ; C1-7 proxy du dos au jeu ; C1-8 un signal suffit ; C1-9 pas de retour à « ferme » ; C1-10 R119 seulement au moment de sortir ; C1-11 marge de 1 m ; C1-12 projection de la fuite.

**Pour `recherche-tactique`** :
- (i) Quand deux défenseurs ont accès au receveur, la ligne la plus haute sort-elle d'abord ? (C1-2)
- (ii) Une vitesse ou une durée de vol qui fait une « passe lente » (C1-1, Σ1).
- (iii) Une distance de soutien qui fait un receveur « isolé » (C1-6).
- (iv) L'orientation du receveur selon la direction de la passe, dans des données de suivi (C1-5, C1-7).
- (v) La durée de l'état de pressing après un déclencheur (C1-9 ; chapitre 7, « quelques secondes »).
- (vi) Qui presse le receveur d'une passe en retrait : les attaquants par l'avant, ou les milieux côté but ?

## À VALIDER PAR RAPHAËL

A. **Qui sort : le plus haut qui arrive avant le contrôle (R126)**, pas le premier arrivé. *Proposition* : c'est ton « protéger l'axe » ; le central tient si un milieu peut y aller (S79). *Autre choix* : le premier arrivé, comme R115.
B. **Une sortie seulement si elle est à temps.** Sans candidat à temps, personne ne sort en vol (S79 `loin`). *Proposition* : garder, c'est la source (A3, A9).
C. **Les cinq signaux et le fait qu'un seul suffise (R127)**, et « presser » qui reste engagé. Le chapitre 6 prévoit « un déclencheur parmi quatre » dans le plan de pressing : c'est l'étape 4, et ces cinq signaux sont ce que le moteur saura détecter pour lui.
D. **La passe lobée et la passe au gardien** restent hors du lot. *Proposition* : les traiter avec le plan de pressing.
E. **Ordre de travail** : (1) le programme de `design-technique` pour S79 et S80 ; (2) ton regard sur S79 et S79 `sans-regle` ; (3) le code ; (4) le lot de 20 graines avec les compteurs ; (5) réévaluer R116 à R125 allumées avec ce lot (chantier 4).
