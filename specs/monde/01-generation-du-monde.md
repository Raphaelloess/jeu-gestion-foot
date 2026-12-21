# Génération du monde fictif

SOURCE : chapitres 2, 3 et 24 de `conception/version-independant/` ; `specs/modele-de-donnees.md` 4.1 ; `specs/monde/00-contrat-joueur.md` ; recherches `recherche/monde/01` (structure : « R1 »), `02` (joueurs : « R2 », faits numérotés), `03` (richesse : « R3 »).
CE QUE LE JOUEUR CHERCHE À FAIRE : démarrer dans un monde qui a déjà vécu vingt saisons : des clubs riches et pauvres, des effectifs crédibles, des jeunes prometteurs, rien d'affiché comme vérité.
Programme de contrôle : `specs/monde/calculs/generation_controle.py` (applique ces règles, imprime les tests T1 à T14). **Lancé par le CEO le 2026-12-21 (graines 42, 7, 18 : tous OK).** Le code C# (`./simu monde --graine N`, `jeu/src/Monde/`) est la référence ; le programme Python n'est plus tenu à jour (ligne M10 non alignée).

## Choix de jeu pour Raphaël (4 seulement ; tout le reste est tranché sur source ou marqué « sans source » SSn)
| # | Question | Options | Recommandation et conséquence |
|---|---|---|---|
| C1 | Taille du monde | A : 4 pays, 220 clubs, 6 800 joueurs (sous le minimum du doc, non retenu) ; B : **6 pays, 334 clubs, environ 10 500 joueurs** ; C : 8 pays, 400 clubs, 12 500 joueurs | **B**. Assez de pays pour des richesses inégales et des flux de joueurs, sans noyer le joueur. C demande plus de noms à relire. |
| C2 | Écart de niveau entre divisions (SS6) | 3 : divisions proches, un promu se maintient facilement ; **4 : écart d'environ 6 à 10 points de niveau moyen entre divisions voisines** ; 5,5 : écart de 9 à 14 points, la montée est un saut | **4**. Aucune source ne donne l'écart de niveau (seulement l'écart d'argent, 4 à 11 fois). Changeable plus tard sans casser les fichiers. |
| C3 | Monde ouvert ou verrouillé (R1 : 3 à 7 champions différents en 20 saisons, source faible) | 0,20 : verrouillé (3 à 4 champions) ; **0,30 : 4 à 6** ; 0,45 : ouvert (6 à 7) | **0,30**. Verrouillé = les mêmes géants gagnent toujours ; ouvert = chaque saison peut surprendre. Le test signale la valeur obtenue, il ne la vise pas. |
| C4 | Pays inégaux ou égalitaires (R3 repère 2) | tous égalitaires (écart de richesse 4 à 6) ; **mélange : 2 égalitaires (Hessmark, Skarnholm), 3 inégaux (Aurelia, Meridia, Dravinia), 1 riche et équilibré (Carrowmoor)** ; tous inégaux (8 à 11) | **Mélange**, comme dans le vrai football (R3 : Allemagne 4,2 contre Espagne 11). Un pays inégal a un ou deux géants qui écrasent la division. |

## Règles
### Graine et reproductibilité
M1. Une graine entière (0 à 2^53−1, borne du plan technique) donne un monde unique ; même graine, mêmes fichiers, octet pour octet. Graine par défaut : 42.
M2. Le générateur n'emploie jamais l'horloge ni l'ordre d'un dictionnaire. Un **flux** par système et par clé : état = graine XOR FNV-1a 64 bits de la clé (`pays:AUR`, `joueurs:AUR-D1-03`, `noms-clubs:AUR`). Tirage uniforme : SplitMix64 (état += 0x9E3779B97F4A7C15, mélange standard), valeur = (sortie >> 11) / 2^53. Tirage normal : Box-Muller, coupé à ±3 (même constante que le moteur). L'ordre des tirages est celui du programme de contrôle.
M3. Les 6 pays sont fixes (tableau ci-dessous) ; la graine ne change que les clubs, l'histoire et les joueurs. Ces réglages vivent dans `jeu/donnees/monde/pays.json`, modifiable par la communauté (ch. 27).
### Pays, pyramide, clubs
M4. Chaque pays a 2 à 4 divisions de taille fixe (R1 : 12 à 24 clubs par division ; petit pays 12) ; total : 334 clubs (doc : 200 à 400).
M5. Chaque frontière a 3 montées et 3 descentes directes pour les pays à 20 clubs et plus, 2 sinon (R1 : « 2 à 3 directes »), **sans barrage** (R1 : 0 ou 1 ; barrage laissé à la spécification des compétitions).
M6. Tailles de division : 1re division 12, 16, 18 ou 20 clubs ; 2e 12 à 22 ; 3e et 4e 12 à 22 (R1 repères). Aucune division à plusieurs groupes.
M7. Chaque club naît d'une ville : habitants = `habitants_ref` du pays × exp(0,9 × z) (SS19). Le nom du club vient de M31. Les clubs d'un pays sont triés par taille de ville (avec bruit) : les plus grands vont en haut de la pyramide au départ de l'histoire.
M8. Revenu de référence (« unités de richesse », UR ; seuls les rapports comptent, R3 « jamais les montants ») : médiane de base de la division 1 = `R1` du pays ; division 2 = R1 / rapport ; division 3 = division 2 / rapport^0,6 ; division 4 = division 3 / rapport^0,4 (R3 : facteur 4 à 11 entre divisions, plus petit en bas ; exposants SS10).
M9. Niveau du club (interne, jamais affiché) : `niveau_cible = 62 + β × ln(revenus / 100) + bruit(σ 1)` avec β = 4 (choix C2). Fondement : la masse salariale explique l'essentiel du classement à long terme (R3 §2, élasticité 0,8). Les 62 et le bruit sont SS6. Plage attendue 15 à 90.
M10. Géants : les n clubs au plus grand « poids de ville » reçoivent un facteur de revenu permanent (tableau). Cible : 40 à 55 % des revenus pour 1 à 2 clubs dans un pays concentré (R1 §2 : 52 % Espagne, 39 % France). Pour un pays équilibré, aucune donnée (SS11).
M11. Masse salariale = `ratio_salaires` × revenus, ratio du pays de 0,54 à 0,70 (R3 §2 : de 54 % à 80 %).
M12. Stade : affluence = `affluence_D1` × (habitants / habitants_ref)^0,4 × coefficient de division (1 ; 0,81 ; 0,69 ; 0,65) ; capacité = affluence / `remplissage` du pays, arrondie à la centaine, plancher 3 000 (1 000 à Skarnholm). Source : élasticité 0,4 à la population ; effets de division 1,24 / 1,17 / 1,06 (R3 §3, une seule étude chacun) ; remplissage 81 à 97 % (R3 §3). Valeurs d'affluence des petits pays et D3/D4 : SS12.
M13. Stratégie de recrutement (ch. 24) : `acheteur` si les revenus sont au-dessus du 60e centile de la division, `formateur` s'ils sont sous le 40e, sinon `equilibre` (SS16).
### Histoire initiale (20 saisons, simple)
M14. Avant la saison -20, les clubs sont rangés par ville (M7) en divisions ; revenus initiaux : ln R = ln(médiane de la division) + 0,45 × z_ville (+ ln(facteur) pour un géant) + 0,25 × z.
M15. Chaque saison, dans chaque division : score = ln(revenus) + η × z (η = 0,30, choix C3) ; classement par score décroissant ; montées/descentes selon M5. Aucun match n'est simulé : l'histoire est un classement tiré, pas un résultat de moteur ; elle ne produit ni buts ni buteurs (SS14).
M16. Après la saison : ln R += 0,25 × (ln médiane de sa nouvelle division + ln poids de ville − ln R) + 0,04 × z. Un promu s'enrichit en 3 à 4 saisons, un relégué s'appauvrit de même (R3 §4 : relégués qui font l'ascenseur, parachutes SS10).
M17. Vainqueur de la coupe nationale : le club de plus grand (ln R + 1,0 × z) de tout le pays. Aucune coupe continentale dans l'histoire (spécification des compétitions, ch. 20).
M18. Prestige du club (0 à 100, caché) : départ = 50 + 5 × ln(R/100) ; chaque saison prestige = 0,9 × prestige + 0,1 × score de classement : 1re division 55 + 45 × (n − rang)/(n − 1), 2e 30 + 25 × ..., 3e 15 + 15 × ..., 4e 5 + 10 × ... (SS13). Le départ pèse encore 12 % après 20 saisons.
M19. Sortie de l'histoire : pour chaque saison -20 à -1 et chaque pays : champion, vainqueur de coupe, promus, relégués (identifiants de clubs), dans `histoire.json` (palmarès, ch. 24 « mémoire des clubs »).
### Effectif d'un club
M20. Effectif : 25 joueurs (26 en 1re division, R2 fait 1 : 25,7 en moyenne) : 3 G, 4 DC, 4 LAT, 2 MDEF, 4 MC (5 en D1), 2 MOFF, 3 AIL, 3 AC (SS2). Ces sous-postes servent seulement à la génération (profil d'attributs) ; le moteur ne les lit pas et le joueur peut jouer partout (« aucun rôle prédéfini »).
M21. Groupe jeunes : 6 joueurs de 16 à 19 ans par club (1 G, 2 DC, 2 MC, 1 AC), repérés par `jeune: true` (SS1). Total : 31 joueurs par club (32 en D1).
M22. Les plafonds, âges et nationalités se génèrent club par club avec le flux `joueurs:<id du club>`, dans l'ordre : effectif puis jeunes ; l'ordre des joueurs du fichier est cet ordre.
### Génération d'un joueur
M23. Âge d'un joueur d'effectif : N(âge moyen du pays + écart du club + écart de poste, σ 4,3), arrondi, plage 18 à 39 ; écart du club N(0 ; 1,5) ; écart de poste : G +0,8 ; D +0,3 ; M −0,3 ; A −0,7 (R2 faits 2, 3, 4, 6 : âge moyen de ligue 24,5 à 27,5, clubs de 21 à 31, gardiens 1,5 an plus vieux que les attaquants ; σ en SS3).
M24. Niveau actuel L (interne) : joueur d'effectif L = N(niveau_cible, σ 5) ; joueur du groupe jeunes L = plafond − marge. Le niveau est donc lié au club (R3 §2) et les écarts entre clubs d'une même division restent faibles devant l'écart entre divisions (SS5).
M25. Marge de progression : marge = max(0, 27 − âge) × 1,8 × V, V uniforme 0 à 1 (SS8). Un joueur d'effectif a `plafond = min(99, L + marge)` ; un jeune a `plafond = N(niveau_cible − 3 + talent_local du pays, σ 6)` coupé à 20..99 puis `L = plafond − marge`. Le fil progression pourra remplacer cette courbe d'âge : il garde les noms de champs.
M26. Attributs : `attribut = L + décalage(poste) − moyenne des décalages des 6 attributs clés du poste + N(0 ; 4)`, arrondi, 1 à 99. Ainsi la moyenne des attributs clés vaut L. Les décalages par poste (G, D, M, A) sont au tableau ; vitesse et accélération sans écart de poste (R2 fait 21), les autres sont SS4. Le gardien est seul à avoir `reflexes`.
M27. Taille (cm) : N(moyenne du poste + `taille_pays`, écart), coupée à 160..205 : G 188,85 σ 4,3 ; D 181,3 σ 6 ; M 179,1 σ 6 ; A 180,7 σ 6 (R2 faits 14 et 15 : gardiens 188,8 ; milieux 179,1 ; les écarts D et A viennent de l'étude grecque : +2,2 et +1,6 cm sur les milieux). `taille_pays` de −0,5 à +1 (ligues de gardiens 186,5 à 191,2, SS18).
M28. Pied : gaucher avec probabilité 0,26 (R2 faits 16, 17 : 26 à 27 %), tous postes (SS7). `pied_faible` : 100 avec probabilité 0,03 (ambidextres, fait 16), sinon N(50 ; 15) coupé à 10..90 (50 = la population de l'étude, modèle de données 4.1).
M29. Champs cachés de progression : `vitesse_progression` N(1 ; 0,15) coupé 0,6..1,4 ; `alea_annuel` N(1,5 ; 0,5) coupé 0,5..3 (points par an) ; `fragilite` N(50 ; 15) coupé 5..95 ; `professionnalisme` et `ambition` N(50 ; 15) coupé 5..95 (SS9). Les noms sont écrits dans `00-contrat-joueur.md`.
M30. Nationalité : étrangère avec probabilité `part_etrangers` du pays × (G 0,65 ; D, M 1 ; A 1,18) (R2 faits 9 à 11 : 42 % en moyenne, gardiens 27,5 %, attaquants 49,7 %). Pays d'origine tiré au poids du nombre de clubs, × 0,4 si ce pays est plus riche que le pays d'accueil (flux à sens unique, ch. 2 ; SS17).
### Noms
M31. Joueur : prénom de la culture de sa nationalité + (racine + suffixe) de la même culture ; nom complet unique dans le monde (60 essais, sinon erreur). Club : (racine + suffixe de lieu) mis dans une forme de club de la culture du pays (« {L} Town », « Sporting {L} », « SV {L} {A} », année 1880 à 1925), unique dans le monde. Ville du club = le lieu. Stade : « Stade de <ville> ». Listes : `jeu/donnees/monde/noms.json` (déjà créé, valeurs de départ) ; formes inspirées de R1 §4 (fréquences : SS15).
M32. Aucun vrai nom (skill `noms-fictifs`) : tout nom vient des listes ; les listes sont relues par la Qualité (prénoms et racines un par un, avec recherche web des lieux et clubs) avant livraison ; toute combinaison reconnue est retirée de la liste.

## Valeurs de départ
| Pays (culture) | Clubs par division | R1 | Rapport D1/D2 | Géants | Part étrang. | Âge moy. | Remplissage | Affluence D1 | Taille | Talent | Salaires | Montées |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Aurelia (latine) | 20-22-20 | 100 | 9 | 2 × 8 | 0,30 | 26,2 | 0,82 | 29 000 | 0 | +0,5 | 0,62 | 3 |
| Carrowmoor (anglaise) | 20-22-22-22 | 160 | 8 | 0 | 0,50 | 26,5 | 0,97 | 38 000 | 0 | 0 | 0,65 | 3 |
| Hessmark (germanique) | 18-18-20 | 130 | 4,2 | 1 × 3 | 0,35 | 26,0 | 0,96 | 36 000 | +1 | +0,5 | 0,54 | 2 |
| Meridia (ibérique) | 20-22 | 70 | 11 | 2 × 9 | 0,25 | 26,5 | 0,81 | 29 000 | 0 | +1 | 0,60 | 3 |
| Skarnholm (nordique) | 12-12-12 | 15 | 4,5 | 0 | 0,20 | 25,0 | 0,90 | 2 500 | +0,5 | 0 | 0,65 | 2 |
| Dravinia (slave) | 16-18-18 | 30 | 7 | 1 × 4 | 0,15 | 25,6 | 0,80 | 9 000 | 0 | +1,5 | 0,70 | 2 |
Habitants de référence : 220 000 ; 250 000 ; 200 000 ; 220 000 ; 30 000 ; 150 000. Valeurs de « Part étrang. » à « Salaires » : bornes dans R1, R2, R3 ; le placement par pays est une proposition (clubs, géants : C4). Aucun de ces pays n'existe.

| Décalage de poste | vis | déc | sang | ant | plac | vit | acc | pas | tir | ctr | dri | tac | dét | tim | réf | Clés (6) |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| G | 0 | 2 | 3 | 4 | 0 | −18 | −12 | −15 | −35 | −12 | −30 | −30 | 0 | 2 | 12 | réflexes, anticipation, sang-froid, décision, détente, timing |
| D | −6 | 0 | −2 | 4 | 8 | 0 | 0 | −6 | −14 | −6 | −12 | 8 | 4 | 2 | — | tacle, placement défensif, anticipation, détente, vitesse, décision |
| M | 4 | 2 | 0 | 0 | −2 | 0 | 0 | 6 | −4 | 4 | 2 | −2 | −4 | 0 | — | passe, vision, contrôle, décision, dribble, timing |
| A | 0 | 0 | 2 | −2 | −16 | 0 | 0 | −2 | 8 | 4 | 6 | −18 | 0 | 2 | — | tir, dribble, vitesse, accélération, contrôle, sang-froid |
Noms complets : vis=`vision`, déc=`qualite_decision`, sang=`sang_froid`, ant=`anticipation`, plac=`placement_defensif`, vit=`vitesse`, acc=`acceleration`, pas=`passe`, tir=`tir`, ctr=`controle`, dri=`dribble`, tac=`tacle`, dét=`detente`, tim=`timing`, réf=`reflexes`. Sous-poste → groupe : G→G ; DC, LAT→D ; MDEF, MC, MOFF→M ; AIL, AC→A. Les sept noms réservés du chapitre 3 (placement_offensif…) ne sont pas générés (aucune règle ne les lit, contrat joueur).

## Données (formats, fichiers sous `jeu/donnees/monde/`)
- `pays.json` : liste de {`id`, `nom`, `culture`, `divisions` (liste de tailles), `r1`, `rapport_d1_d2`, `geants` {`nombre`, `facteur`}, `part_etrangers`, `age_moyen`, `remplissage`, `affluence_d1`, `taille_pays`, `talent_local`, `ratio_salaires`, `montees`, `habitants_ref`} : le tableau ci-dessus.
- `noms.json` : voir M31. `sorties/monde/<graine>/clubs.json` : liste de {`id` (`AUR-D2-07`, numéro dans la division, classement de fin d'histoire), `nom`, `pays`, `division` (1 à 4), `ville` {`nom`, `habitants`}, `fondation` (année ou `null`), `revenus` (UR, décimal), `masse_salariale`, `prestige` (0 à 100), `niveau_cible` (caché, jamais affiché), `strategie`, `stade` {`nom`, `capacite`}}.
- `sorties/monde/<graine>/joueurs.json` : liste de {`id` (`AUR-D2-07-J12`), `club`, `nom`, `prenom`, `nationalite`, `poste_origine` (G, DC, LAT, MDEF, MC, MOFF, AIL, AC), `jeune` (oui/non), `age` (16 à 39), `taille`, `pied`, `pied_faible`, `attributs` (objet : les 14 attributs de M26, plus `reflexes` pour le gardien), `plafond` (20 à 99), `vitesse_progression`, `alea_annuel`, `fragilite`, `professionnalisme`, `ambition`}. Tout est caché au joueur (modèle de données §1).
- `sorties/monde/<graine>/histoire.json` : voir M19. En-tête de chaque fichier : `graine`, `version_generateur`. Nombres avec un point. Le passage vers les fichiers d'équipe du moteur (`jeu/donnees/equipes/`) relève d'une autre tâche.

## Ce que le joueur voit
Rien de chiffré : les champs ci-dessus sont cachés (ch. 1, aucune vérité affichée). Seuls sont visibles le nom, la ville, le stade, le pays, la division, le palmarès. Aucun staff ne signe d'estimation ici.

## Ce que font les clubs adverses
Ils sont générés par les mêmes règles que le club du joueur ; aucun club n'a de bonus caché. Le joueur choisit son club après la génération.

## Trois exemples chiffrés (calculs à la main, lancer le programme pour les chiffres exacts)
1. Courant : Carrowmoor, 1re division, revenus 160 UR. `niveau_cible` = 62 + 4 × ln(1,6) = 63,9. Milieu de 27 ans, tirage z = +0,4 : L = 63,9 + 2 = 65,9 ; marge 0 ; `plafond` = 66 ; passe = 65,9 + 6 − 3 (moyenne des clés du milieu) ± 4 = 68,9 ± 4.
2. Limite : Skarnholm, 3e division, médiane de base 15 / 4,5 / 4,5^0,6 = 1,35 UR. `niveau_cible` = 62 + 4 × ln(0,0135) = 44,8. Jeune de 17 ans, V = 0,9 : marge = 10 × 1,8 × 0,9 = 16,2 ; plafond tiré 41,8 ; L = 25,6 ; aucun attribut sous 1.
3. Où le joueur se trompe : même jeune avec V = 1 et plafond tiré 50 : L = 32, attributs bas, mais plafond supérieur à celui d'un titulaire de son club. S'il écarte ce jeune sur ses attributs, il manque un joueur qui devient titulaire en 4 ou 5 saisons.

## Cas limites
- Valeur tirée hors plage : coupée à la plage (taille 160..205, attributs 1..99, plafond ≤ 99).
- Plafond jamais inférieur au niveau actuel arrondi moins 1 (test T5).
- Pays à 12 clubs : 2 montées et 2 descentes (au plus 4 clubs mobiles sur 12).
- Nom en double après 60 essais : le générateur échoue avec l'identifiant du club, jamais un nom dupliqué.
- Fichier `pays.json` modifié par la communauté : refusé si une division a moins de 4 clubs, si le total sort de 200 à 400 clubs ou de 8 000 à 15 000 joueurs.

## Tests décidables (T1 à T14, tous dans le programme ; un échec = code de sortie 1)
T1 même graine deux fois = même empreinte ; T1b graine 43 ≠ graine 42. T2 200 à 400 clubs, 8 000 à 15 000 joueurs. T3 noms de clubs uniques, noms de joueurs uniques. T4 attributs 1..99, tailles 160..205. T5 plafond ≥ niveau actuel − 1. T6 3 gardiens, 25 joueurs d'effectif (26 en D1) par club. T7 âges 16 à 39, âge moyen d'effectif entre 25 et 27. T8 taille moyenne des gardiens 186 à 191. T9 gauchers 20 à 28 %. T10 niveau moyen D1 > D2 > D3. T11 corrélation niveau du club / niveau de l'effectif > 0,9. T12 `niveau_cible` de 15 à 90. T13 capacités ≥ 1 000, revenus > 0, prestige 0 à 100. T14 chaque nom de joueur sort des listes de `noms.json`.
SIGNAUX (imprimés, jamais des cibles) : part des jeunes dont le plafond atteint le niveau médian de D1 ; âge moyen par poste (ordre G > D > M > A attendu) ; pour chaque pays : part de joueurs étrangers, part de 10 ans passés en D1 (R3 §4 : environ 0,68), nombre de champions en 20 saisons (3 à 7, R1, source faible), part des revenus des 2 premiers (R1 : 40 à 55 % en pays concentré), rapport haut/bas de D1 (R3 : 3,5 à 6, jusqu'à 10 avec géants) et rapport D1/D2. Un signal hors fourchette sert à chercher un défaut ; on ne règle jamais un paramètre pour entrer dans la fourchette.

## Comment vérifier
Le CEO lance : `python3 -I specs/monde/calculs/generation_controle.py 42` (puis graines 7 et 18). On doit voir 15 lignes « OK  T… » (code C#), puis une ligne par pays. Raphaël lit seulement : « 15 OK, 0 ÉCHEC », nombre de clubs et de joueurs, et les 6 noms de pays. Il peut ouvrir `jeu/donnees/monde/noms.json` et dire si un nom lui rappelle un vrai nom.

## Critères d'acceptation
Après codage (`tech-dev-simulation`) : le générateur écrit les trois fichiers de `genere/42/`, le programme de contrôle donne les mêmes empreintes que le code (même graine), T1 à T14 passent sur les graines 42, 7 et 18, et le code lit `pays.json` (changer `affluence_d1` change les stades sans toucher au code).

## Hors périmètre
Progression, vieillissement, blessures (autre fil, `00-contrat-joueur.md`) ; matchs et moteur ; contrats, salaires individuels, valeurs de marché (spécification du marché) ; calendrier, coupes, coupe continentale, barrages (ch. 20) ; sélections nationales (ch. 21) ; météo, inflation (ch. 2) ; entraîneurs et staff du monde (ch. 24) ; écrans ; passage vers `jeu/donnees/equipes/`.

## Sans source (liste fermée pour la Recherche)
SS1 taille du groupe jeunes (6) et effectif 25 hors D1 · SS2 répartition par poste 3/8/8/6 (R2 point 1 : « 3 / 8-9 / 8 / 5-6 ») · SS3 écart-type d'âge 4,3 et écart club 1,5 (R2 point 2) · SS4 décalages de poste hors vitesse/accélération (R2 point 8) · SS5 écart-type de niveau 5 dans un club, bruit d'attribut 4 · SS6 niveau de base 62, β = 4, écart de niveau entre divisions (R2 point 6, choix C2) · SS7 gauchers par poste, pied faible (R2 point 4) · SS8 courbe de marge de progression (R2 point 7) · SS9 lois de fragilité, professionnalisme, ambition, vitesse, aléa · SS10 exposants 0,6 et 0,4 des divisions basses, parachutes non codés (R3 non établi 2) · SS11 géants des pays équilibrés (R1) · SS12 affluences de Skarnholm, Dravinia, 3e-4e divisions · SS13 formule de prestige · SS14 coupe nationale et histoire sans matchs · SS15 fréquence de chaque forme de nom de club (R1 §4) · SS16 règle des stratégies de clubs · SS17 flux d'étrangers 0,4 · SS18 taille par pays sur les joueurs de champ · SS19 distribution des villes (σ 0,9) · SS20 répartition des noms (prénom × racine × suffixe).

## À VALIDER PAR RAPHAËL
C1 à C4 en tête de fichier. Aussi : (a) aucune histoire de joueurs (pas de retraités ni de records individuels) à la naissance du monde : le monde commence avec des effectifs neufs et des clubs qui ont un passé ; option alternative, simuler les carrières (beaucoup plus long) ; (b) les 6 pays et leurs noms inventés.


**Mise à jour 2026-12-21 (Qualité)** : racines et formes de noms recomposant de vrais noms retirées de `noms.json` (M32 : vérification par recherche web des 334 clubs de la graine 42, rapport `recherche/monde/04-verification-des-noms.md`). Les signaux (haut/bas de revenus 124 en Aurelia, 1 champion sur 20 ans, 0,83 à 0,90 du temps en D1) viennent des choix C3, C4 et de M16, M10 : à instruire par la Recherche avant tout réglage (jamais une cible).
