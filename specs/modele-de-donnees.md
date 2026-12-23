# Modèle de données commun

Tenu par le concepteur technique (`design-technique`). Créé le 2026-12-10, à la relecture de `specs/moteur-de-match/01-etapes-1-2.md` (« la spécification »). Mis à jour le même jour, après la reprise de la spécification par `design-tactique`, puis après la retouche ciblée « course du joueur et règles du placement » (section 11). Mis à jour le 2026-12-11 après la mission « ballon naturel » (R12, R52, R67 récrites ; R91 à R96 nouvelles ; points à valider `[AV 30]` à `[AV 35]`) : glossaire, repère du terrain, compte des réglages, état interne du ballon. Mis à jour le 2026-12-11 après les tâches 2.1, 2.1b et 2.1c (reprises demandées par le CTO) : gardien provisoire (4.1), `sans_erreur` sur un duel forcé et S39 (4.7), « éliminé jusqu'au pas » et « choix de course au ballon en l'air » (5, 5.1), `porteur` et `defenseur` d'un duel aérien (6.4). Aucun réglage n'est ajouté : les comptes de 4.6 ne changent pas.

**À lire avant tout.**

- Ce fichier dit quels mots et quels champs existent, avec leur type et leur plage, pour que la même chose porte le même nom partout. Il ne contient **aucune règle du jeu** (elles sont dans les spécifications) et **aucune valeur d'équilibrage** (elles sont dans la spécification, puis dans les fichiers de réglage).
- **État : proposition.** Il décrit la spécification **telle qu'elle a été reprise le 2026-12-10** (section finale « Réponses à la relecture technique »). Elle n'est pas validée par Raphaël. Ce qui dépend d'une de ses questions est marqué `[Q1]` à `[Q7]` ou `[AV]`, comme dans la spécification ; les quatre points ajoutés à la reprise sont marqués `[AV 20]` à `[AV 23]` ; le point 24 (course du joueur), ajouté à la retouche du 2026-12-10, est marqué `[AV 24]`.
- **Rien n'est codé.** Les dossiers `jeu/donnees/…` cités ici n'existent pas encore.
- Quand la spécification ne dit pas une chose, ce fichier écrit **« À PRÉCISER »** et renvoie à la section 9. Il ne comble rien.
- Les enveloppes (entrée du match, lignes du journal, forme des fichiers) appartiennent au plan technique (`technique/plan-technique.md`, version 0.3). Elles sont recopiées ici pour mémoire : en cas d'écart, le plan fait foi. **Le plan 0.3 n'a pas encore repris les demandes 12 à 17 de la spécification** : tout champ marqué « demandé » ci-dessous existe dans la spécification, pas encore dans le plan.
- Tous les champs des joueurs sont cachés au joueur du jeu final (chapitre 1 du doc, « aucune vérité affichée »).

## 1. Conventions d'écriture

| Sujet | Convention | D'où elle vient |
|---|---|---|
| Noms de champs, de valeurs, de genres | Minuscules, sans accent, mots séparés par `_` (`placement_defensif`, `ballon_mort`) | Usage de la spécification |
| Noms de fichiers et de scénarios | Minuscules, mots séparés par `-` (`base-442`, `equipe-a`) | Usage de la spécification |
| Gestes | Majuscules (`PASSER`) | Plan technique, liste d'actions |
| Valeurs de réglage | `domaine.nom` (`passe.erreur_angle`) | Plan technique, « Réglages d'équilibrage » |
| Chemin d'un réglage tactique | À partir de `reglages`, avec des points (`consignes.progression.tempo`, `roles.defense.risque_passe`) | R88 |
| Nombres dans les fichiers | Avec un point, jamais une virgule. La spécification, écrite en français, emploie la virgule : à convertir en créant les fichiers | Plan technique, « Données » |
| Temps | En pas. Dix pas par seconde. Le pas 0 est l'état de départ (le coup d'envoi, ou la mise en place d'une situation) : rien n'y est joué. Le premier pas joué est le pas 1 ; il décide sur l'état du pas 0. La trame du pas k montre l'état à la fin du pas k | Règle R1, « Numérotation des pas » ; plan technique |
| Distances, vitesses, accélérations | Mètres, mètres par seconde, mètres par seconde au carré | Spécification, « Données » |
| Angles | Degrés. Positif : vers la gauche du joueur (section 3) | Notations `[AV 23]` |
| Taille d'un joueur | Centimètres | Spécification |
| Champ vide | La valeur `null` | « Formes communes » |

Types employés dans ce fichier : **entier**, **décimal**, **texte**, **oui ou non**, **liste**, **table** (clé → valeur), **point** (deux nombres entre crochets), **objet joueur** (`{"equipe": "B", "numero": 4}` : un joueur d'une équipe quelconque), **vide** (le champ existe et vaut `null`).

## 2. Les mots communs

Un mot, un sens. Toute spécification à venir reprend ces mots tels quels.

| Mot | Sens | Défini par |
|---|---|---|
| pas | La plus petite unité de temps : un dixième de seconde | R1 |
| état du pas | L'état du terrain à la fin du pas précédent : celui sur lequel les vingt-deux joueurs décident | R1 |
| période | Une des deux moitiés du match. Elle dure un temps de **ballon en jeu** fixé, pas un temps d'horloge `[Q6]` | R4 |
| ballon en jeu | Les pas compris entre un événement `remise_en_jeu` et le `ballon_mort` suivant | R4, R66, R67 |
| équipe A, équipe B | Les deux équipes d'un match. Écrites `A` et `B` dans le journal | « Sortie » |
| numéro | L'identifiant d'un joueur dans son équipe, de 1 à 99. Les deux équipes peuvent avoir les mêmes numéros : un joueur se désigne donc par son équipe **et** son numéro | « Entrée : un joueur » |
| emplacement | Une des onze places de la tactique, de 1 à 11. Les photos et les rôles parlent d'emplacements ; la composition dit quel numéro occupe quel emplacement `[AV]` | « Entrée : une équipe », point 19 |
| gardien | Le joueur dont le champ `gardien` vaut « oui ». Son numéro est écrit dans l'en-tête du journal (demande 13) | Notations |
| joueur de champ | Tout joueur sauf le gardien | Notations |
| gardien provisoire | Le gardien des étapes 1 et 2. Remplacé à l'étape 7 | R68 à R74 |
| porteur | Le joueur qui tient le ballon (ballon `tenu`). Seule exception, pour R75 et R76 : après un contrôle raté, le joueur qui l'a raté en tient lieu jusqu'au prochain contact | R11, R31, R75 |
| possession | L'équipe du dernier joueur à avoir eu le ballon `tenu`. Mesurée en temps `[Q3]` | R17 |
| phase | L'état de jeu d'une équipe : `relance`, `attaque_placee`, `bloc_defensif`, `phase_arretee` `[AV]` | R18 |
| zone | Une des vingt cases du terrain : quatre hauteurs, cinq couloirs `[AV]` | R20 |
| photo | La position des onze emplacements pour une zone de ballon et un état de possession | R21 ; chapitre 6 |
| rôle | Un jeu de seize curseurs. Chaque emplacement en a trois : `relance`, `attaque_placee`, `defense` | R19 ; chapitre 6 |
| curseur | Un réglage d'un rôle, à cinq crans `[AV]` | Notations |
| consigne | Un réglage collectif de l'équipe, par phase | Chapitre 6 |
| cran | La valeur d'un curseur ou d'une consigne : 1 à 5, 3 neutre `[AV]` | Notations |
| ligne défensive, meneur | Les joueurs de champ les plus bas de la photo de référence, et celui qui fixe leur hauteur `[AV]` | R22 |
| ligne du milieu | Les joueurs de champ les plus bas de la même photo, une fois retirée la ligne défensive. Aucune règle du moteur ne la lit : elle n'existe que pour l'en-tête du journal et la mesure des passes entre les lignes. Pas de meneur `[AV 20]` | R90 |
| direction du but adverse | La direction qui va du point considéré au centre du but adverse (u = 105, v = 0), pas l'axe u | Notations |
| défenseur désigné | Le joueur sans ballon qui sort sur le porteur (étape 2) | R75 |
| geste | Ce qu'un joueur tente avec le ballon ou contre un adversaire. Une tentative, jamais un résultat | Plan technique ; R87 |
| motif | Pourquoi un joueur se déplace. Écrit pour comprendre le match, sans effet sur la physique | Plan technique ; R87 |
| duel | Une confrontation directe entre deux adversaires pour le ballon, résolue en une fois `[Q2]`. Sa `sorte` : `sol` ou `aerien` | R81, R85 |
| conduite | Une suite de décisions `CONDUIRE` sans autre choix entre elles : une seule conduite, un seul événement | R61 |
| remise en jeu | Le retour du ballon en jeu après un ballon mort `[Q4]` | R65 à R67 |
| lieu de la remise | Le point où la remise sera jouée, connu dès le pas du ballon mort. Ce n'est plus l'endroit où se trouve le ballon pendant le ballon mort `[AV 33]` | R65, R66 |
| ballon rapporté (« porté ») | Ballon `mort` ramassé par le tireur de la remise : il suit sa position jusqu'au lieu de la remise. Ce n'est pas un ballon `tenu` : le champ `porteur` reste vide `[AV 33]` | R93 |
| renvoi | Après un but, le ballon `mort` envoyé au sol par le gardien vers le centre. Ce n'est pas une `passe` : aucun événement `[AV 33]` | R94 |
| limite (abords) | Le rectangle que ni le ballon sorti ni le joueur qui va le chercher ne dépassent : le terrain agrandi de `hors_terrain.marge` `[AV 32]` | R91, R9 |
| filet | La boîte derrière chaque but (7,32 de large, 2,44 de haut, `hors_terrain.profondeur_filet` de profondeur) où finit le ballon d'un but `[AV 32]` | R92 |
| engagement | Le coup d'envoi qui suit un but, joué seulement quand chacun est dans sa moitié et l'adversaire hors du rond central `[AV 34]` | R95 |
| valeur de réglage | Un nombre nommé dont une règle a besoin. Ni un seuil de test, ni un fait du football | « Les valeurs de réglage du moteur » |
| seuil | La fourchette ou le sens attendu d'un test. Vit dans `specs/equilibrage/`, jamais dans une règle | Plan technique |
| empreinte | La courte suite de caractères qui prouve que deux matchs sont identiques | Plan technique |

## 3. Les repères

Convention fixée à la reprise (Notations, « Convention de repère »). C'est un choix de construction que le doc ne fait pas : `[AV 23]`.

| Repère | Axes | Plage | Sert à |
|---|---|---|---|
| Terrain (journal) | `[x, y]`. Origine au centre du terrain. Vu de dessus : x vers la droite (la longueur), y vers le haut (la largeur). Repère direct. Au centimètre | x de −52,5 à +52,5 ; y de −34 à +34. Depuis le 2026-12-11 `[AV 32]`, deux exceptions, dans les trames seulement : le ballon `mort` et le joueur de motif `remise` peuvent aller jusqu'à ±(52,5 + `hors_terrain.marge`) en x et ±(34 + `hors_terrain.marge`) en y (R91, R9) | Toute position écrite dans le journal |
| Équipe (règles, tactiques) | `[u, v]`. u est la distance à sa propre ligne de but. v est la position en largeur, positive à droite quand on regarde le but adverse | u de 0 à 105 ; v de −34 à +34 | Les photos, les règles, les situations de test |
| But (tir) | `[y, h]`. y est le y du repère du terrain au passage de la ligne de but (le centre du but est en y = 0), h la hauteur | y sans limite ; h à partir de 0 | `vise_but` et `franchit` d'un tir |

- **Passage du terrain à l'équipe.** u = 52,5 + `sens` × x ; v = −`sens` × y. Dans l'autre sens : x = `sens` × (u − 52,5) ; y = −`sens` × v. `sens` (+1 ou −1) est celui de l'équipe dans le dernier événement `debut_de_periode` ; +1 : elle attaque vers les x croissants.
- **Repère du but.** Pour le tireur, sa largeur v sur la ligne vaut −`sens` × y. « Le poteau de droite » est à droite du tireur qui regarde le but : v = +3,66, donc y = −`sens` × 3,66 dans le journal.
- **Angles.** Un angle positif tourne dans le sens inverse des aiguilles d'une montre dans le repère du terrain : pour un joueur, quelle que soit son équipe ou la période, c'est vers sa gauche (vers les v décroissants quand il regarde le but adverse). Dans le repère d'équipe, tourner (du, dv) d'un angle a donne (du × cos a + dv × sin a ; −du × sin a + dv × cos a).
- **Exemples et situations de test** : écrits en (u ; v) dans le repère de l'équipe A, avec `sens` +1 pour A, donc x = u − 52,5 et y = −v.
- **Dimensions fixes du terrain** (ce ne sont pas des valeurs de réglage) : 105 × 68 ; ligne médiane à u = 52,5 ; but de 7,32 sur 2,44 ; surface de réparation de 16,5 sur 40,32 ; point du six mètres à u = 5,5. Une situation de test peut déclarer un terrain plus petit (seules S01 et S02 le font).
- **Constantes fixes** (ni dimensions, ni valeurs de réglage) : la coupure d'un tirage z à −3 et +3, par plafonnement (Notations) ; les huit candidats tous les 45 degrés de R27 ; la durée d'un pas, 0,1 s.
- **Zones** `[AV]` : hauteur h de 1 (la plus proche de son but) à 4, bandes de 26,25 mètres ; couloir c de 1 (aile gauche) à 5 (aile droite), bandes de 13,6 mètres. Centre de la zone (h, c) : u = 13,125 + 26,25 × (h − 1) ; v = −27,2 + 13,6 × (c − 1).

## 4. Les entrées

### 4.1 Joueur

Dix-sept champs. Fichier : `jeu/donnees/equipes/`, dans le fichier de son équipe.

| Champ | Type | Plage | Lu par | Nommé par le chapitre 3 |
|---|---|---|---|---|
| `numero` | entier | 1 à 99, unique dans l'équipe | — | — |
| `gardien` | oui ou non | un seul « oui » par équipe | R68 à R74 | — |
| `vision` | entier | 0 à 100 | R33 | Oui |
| `qualite_decision` | entier | 0 à 100 | R48 | Oui |
| `sang_froid` | entier | 0 à 100 | R48 | Oui |
| `anticipation` | entier | 0 à 100 | R57 | Oui |
| `placement_defensif` | entier | 0 à 100 | R22 | Oui |
| `vitesse` | entier | 0 à 100 | R7 | Non `[AV]` |
| `acceleration` | entier | 0 à 100 | R7 | Non `[AV]` |
| `passe` | entier | 0 à 100 | R37, R38, R51 | Non `[AV]` |
| `tir` | entier | 0 à 100 | R40, R51, R54 | Non `[AV]` |
| `controle` | entier | 0 à 100 | R59 | Non `[AV]` |
| `dribble` | entier | 0 à 100 | R47, R83 | Non `[AV]` |
| `tacle` | entier | 0 à 100 | R47, R83 | Non `[AV]` |
| `taille` | entier, en centimètres | 150 à 210 | R85 | Non `[AV]` |
| `detente` | entier | 0 à 100 | R85 | Non `[AV]` |
| `timing` | entier | 0 à 100 | R85 | Non `[AV]` |

- L'échelle de 0 à 100 est une proposition `[AV]` (point 9 de la spécification). Les règles n'emploient que n(attribut) = valeur / 100.
- Le gardien provisoire ne lit aucun de ses attributs : pour ses passes, tous valent `gardien_provisoire.niveau` (R71, R73). **Précisé le 2026-12-11 (reprises après les tâches 2.1b et 2.1c)** : cela vaut pour toute règle qui lirait un de ses attributs. Sa vitesse maximale et son accélération maximale sont `gardien_provisoire.vitesse` et `gardien_provisoire.acceleration` partout où une règle les emploie : R8 et son freinage, le temps d'accès de R57, la part de course de R51 (codé, tâche 2.1b). Sa réaction dans R57 se calcule avec `gardien_provisoire.niveau` / 100 à la place de n(`anticipation`), soit 0,3 s avec les valeurs de départ : **écrit sous R57, pas encore codé** (tâche séparée, avant la tâche 2.4). Aucun réglage nouveau.
- **Chantier 2 (2026-12-20, `05-chantier-2-tir-et-gardien.md`, **codé le 2026-12-21**, éteint par défaut) : trois champs de plus, vingt au total.** `pied` : texte, `droit` ou `gauche`, tous les joueurs, lu par R132 (chapitre 3 : « pied faible distinct ») ; `pied_faible` : entier, 0 à 100, tous, R132 (50 = la population de l'étude 2024, 100 = ambidextre) ; `reflexes` : entier, 0 à 100, lu seulement pour un gardien, R135 (mot du chapitre 7). Absents du fichier : `droit`, 50, 50, et l'en-tête du journal le signale : champ `attributs_par_defaut`, la liste triée des noms absents d'au moins un joueur, écrit seulement quand une règle allumée les lit (R131 avec R132, ou R135) ; absent sinon, comme avant. **Depuis D1 (lot de corrections du diagnostic, codé le 2026-12-21)** : `reflexes` n'y est cité que s'il manque à au moins un GARDIEN (il n'est lu que pour lui) ; `equipe-forte.json` et `equipe-faible.json` l'écrivent pour leur gardien (40 et 80), les joueurs de champ ne l'ont pas ; `equipe-a.json` et `equipe-b.json` ne changent pas. Les trois champs sont **facultatifs** dans le fichier d'équipe : les fichiers d'avant restent valides. Cachés au joueur. Avec R139, le gardien lit `vitesse` et `acceleration` (R7) au lieu de `gardien_provisoire.vitesse` et `.acceleration` ; sa réaction dans R57 : **lecture retenue par la Technique, à valider** : son attribut `anticipation` quand R139 est allumée, sinon `gardien_provisoire.niveau` (relecture, point 3).
- Noms réservés par le chapitre 3, pas encore lus par une règle, donc absents des fichiers d'essai : `placement_offensif`, `discipline`, `creativite`, `volume_de_course`, `intelligence_tactique`, et pour le gardien `jeu_au_pied`, `jeu_haut`. Toute spécification à venir qui en a besoin reprend ces noms.

### 4.2 Équipe

| Champ | Type | Contenu |
|---|---|---|
| `nom` | texte | Fictif. Aux étapes 1 et 2 : « équipe A », « équipe B » |
| `joueurs` | liste de joueurs (4.1) | Onze joueurs à ces étapes ; pas de remplaçant |
| `composition` | table, emplacement (1 à 11) → `numero` | Quel joueur occupe quel emplacement |

Fichiers d'essai nommés par la spécification : `equipe-a`, `equipe-b` (onze joueurs numérotés de 1 à 11, le numéro 1 gardien, l'emplacement k occupé par le numéro k, attributs à 50, taille à 180).

### 4.3 Tactique (les réglages tactiques)

Fichier : `jeu/donnees/tactiques/<nom>.json`. Enveloppe du plan technique : `version_format` (entier), `nom` (texte), `reglages` (ci-dessous). Fichier d'essai nommé par la spécification : `base-442`.

**`reglages.photos`** : liste de 40.

| Champ | Type | Plage |
|---|---|---|
| `etat` | texte | `avec_ballon`, `sans_ballon` |
| `hauteur` | entier | 1 à 4 |
| `couloir` | entier | 1 à 5 |
| `positions` | table, emplacement → point `[u, v]` | Repère d'équipe. Les onze emplacements. La position du gardien est reçue et non lue (R73) : `photos.positions.1` figure toujours parmi les réglages non lus |
| `variantes` | — | `null` à ces étapes (étape 5) |

**`reglages.roles`** : table, emplacement → trois rôles (`relance`, `attaque_placee`, `defense`), chacun portant les seize curseurs. Un curseur : entier, 1 à 5 `[AV]`. **Les onze emplacements sont obligatoires, le 1 (gardien) compris** : ses trois rôles sont reçus et déclarés non lus sous le nom `roles.1` (R88).

| Curseur | Groupe (chapitre 6) | Lu à l'étape | Dans quel rôle | Règle |
|---|---|---|---|---|
| `rayon_liberte` | Sans le ballon, équipe en possession | 1 `[AV]` | `relance`, `attaque_placee` | R27 |
| `decrochage_profondeur` | idem | Non lu (étape 3) | Aucun à ces étapes ; à l'étape 3 : `relance`, `attaque_placee` | — |
| `interieur_largeur` | idem | Non lu (étape 3) | idem | — |
| `entre_les_lignes` | idem | Non lu (étape 3) | idem | — |
| `entree_surface` | idem | Non lu (étape 3) | idem | — |
| `soutien` | idem | Non lu (étape 3) | idem | — |
| `risque_passe` | Balle au pied | 1 | `relance`, `attaque_placee` | R36 (passes seulement, pas le centre) |
| `longueur_passe` | idem | 1 | `relance`, `attaque_placee` | R39 |
| `conduite` | idem | 1 | `relance`, `attaque_placee` | R44 |
| `dribble` | idem | 2 | `relance`, `attaque_placee` | R47 |
| `tir` | idem | 1 | `relance`, `attaque_placee` | R41 |
| `centre` | idem | 1 | `relance`, `attaque_placee` | R43 |
| `effort_pressing` | Équipe sans ballon | 2 | `defense` | R75, R76 |
| `serrage_marquage` | idem | 2 | `defense` | R78 |
| `agressivite_duel` | idem | 2 | `defense` | R80, R82 |
| `rigueur_replacement` | idem | 1 | `defense` | R28 |

Un curseur présent dans un rôle où il n'est pas lu est déclaré non lu, une seule fois, sous la forme `roles.<rôle>.<curseur>` (`roles.defense.risque_passe`). Les cinq curseurs non lus du groupe « sans le ballon, équipe en possession » le sont dans les trois rôles : quinze lignes (`roles.relance.soutien`, `roles.attaque_placee.soutien`, `roles.defense.soutien`, et de même pour les quatre autres). Le gardien provisoire ne lit aucun curseur : pour lui, `risque_passe` et `longueur_passe` valent le cran 3 (R71).

**`reglages.consignes`** `[Q5]` pour toutes celles qui sont lues.

| Clé | Type | Plage | Lu à l'étape | Règle |
|---|---|---|---|---|
| `relance.type` | texte | `courte`, `mixte`, `longue` | 1 | R39 ; s'applique aussi aux passes du gardien provisoire (R71) `[AV 22]` |
| `relance.cible_gardien` | — | `null` | Non lu (étape 7) | — |
| `relance.premiere_ligne` | — | `null` | Non lu (étape 3) | — |
| `progression.tempo` | — | `null` | Non lu (non rattaché `[AV]`) | — |
| `progression.largeur` | entier | 1 à 5 | 1 | R25 |
| `progression.cote_prefere` | — | `null` | Non lu (non rattaché `[AV]`) | — |
| `progression.recherche` | — | `null` | Non lu (étape 3) | — |
| `dernier_tiers.centres` | — | `null` | Non lu (étape 3) | — |
| `dernier_tiers.tirs_de_loin` | entier | 1 à 5 | 1 | R41 |
| `dernier_tiers.patience` | — | `null` | Non lu (non rattaché `[AV]`) | — |
| `transition_offensive` | — | `null` | Non lu (étape 4) | — |
| `transition_defensive` | — | `null` | Non lu (étape 4) | — |
| `bloc.hauteur` | entier | 1 à 5 | 1 | R23 |
| `bloc.hauteur_ligne` | entier | 1 à 5 | 1 | R23 |
| `bloc.compacite` | entier | 1 à 5 | 1 | R24 |
| `bloc.piege_hors_jeu` | — | `null` | Non lu (étape 3) | — |
| `bloc.agressivite_tacles` | entier | 1 à 5 | 2 | R80, R82 |

**Les autres clés de `reglages`**, toutes reçues et non lues à ces étapes, `null` si elles ne sont pas fournies : `philosophie`, `structure_de_securite`, `occupation`, `groupes_de_rotation`, `liens`, `circuits`, `regles_sur_mesure`, `plan_de_pressing`, `consignes_ciblees`, `gestion_du_match`, `coups_de_pied_arretes`, `plans_et_scenarios`. Les clés sont obligatoires ; une valeur non `null` est transmise sans contrôle de forme, tant que la spécification de son étape n'a pas fixé cette forme (demande 5).

### 4.4 Scénario

Fichier : `jeu/donnees/scenarios/`. Un scénario dit quelles équipes jouent et avec quelles tactiques ; il ne fixe pas les graines (plan technique). **Sa forme n'est fixée ni par le plan ni par la spécification : À PRÉCISER avec la Technique.**

| Nom | Contenu | Nommé par |
|---|---|---|
| `base` | `equipe-a` contre `equipe-b`, tactique `base-442` des deux côtés | La spécification |
| `bloc-hauteur-1`, `bloc-hauteur-5`, `compacite-1`, `compacite-5`, `bloc-large`, `bloc-etroit`, `relance-courte`, `relance-longue`, `tirs-de-loin-1`, `tirs-de-loin-5`, `largeur-1`, `largeur-5`, `agressivite-1`, `agressivite-5` | `base`, avec une seule ligne changée dans la tactique de l'équipe A | La liste des tests (`specs/equilibrage/01-tests-decidables-etapes-1-2.md`) |

Tactiques d'essai que la liste des tests ajoute : `base-442-etroit`, `base-442-large` (convention M6 de cette liste). Ces deux lignes viennent de la liste des tests telle qu'elle était à la première relecture ; elle n'a pas été relue à cette mise à jour (l'Équilibreur la reprend).

### 4.5 Entrée du match

Fixée par le plan technique. Rien n'entre dans un moteur par un autre chemin.

| Champ | Contenu aux étapes 1 et 2 |
|---|---|
| `graine` | La graine du match |
| `equipes` | Pour chacune : l'équipe (4.2) et sa tactique (4.3) |
| `conditions` | Neutres (R16) |
| `reglages_moteur` | Les valeurs de réglage (4.6) |
| `interventions` | Vide |
| `options` | Écrire ou non les positions. Ne change jamais le match |

### 4.6 Valeurs de réglage du moteur

Fichier : `jeu/donnees/reglages/`, fichier du moteur `agents`. Forme fixée par le plan technique : pour chaque nom `domaine.nom`, une `valeur`, une `unite`, un `mecanisme`.

**Ce fichier ne recopie pas les valeurs** : elles vivent dans la spécification (tableau « Les valeurs de réglage du moteur »), puis dans le fichier de réglages, tenu par l'Équilibreur. Deux copies finiraient par se contredire. Ici, seulement les domaines et leur compte, pour contrôle : **192 valeurs, 34 domaines** depuis le 2026-12-12 (`chasse.marge_attente` ajoutée par la variante 2.1e de R57, domaine `chasse` de 1 à 2 ; empreinte des réglages rendue par le code : `2cef.cd47.993b`, à vérifier par le CEO). Avant : **191 valeurs** depuis le 2026-12-11 (183 recomptées ligne à ligne après la reprise, plus trois à la retouche du 2026-12-10, puis, à la mission « ballon naturel » : `ballon.frottement` retirée, `ballon.roulement_base`, `ballon.roulement_par_vitesse` et `ballon.air` ajoutées, le domaine `ballon` passant de 7 à 9 ; deux domaines nouveaux, `hors_terrain` (2 valeurs : `marge`, `profondeur_filet`) et `engagement` (1 valeur : `rayon_rond`)). Le tableau ci-dessous est à jour pour `ballon` ; les deux domaines nouveaux s'y ajoutent. Deux unités nouvelles : « m/s² par m/s » et « m/s² par (m/s)² ». **Proposées le 2026-12-12 (point 41), non comptées** tant que Raphaël ne les a pas validées : `temporisation.usure` (note par seconde, unité nouvelle) et `temporisation.delai_usure` (pas). Si elles sont retenues : 194 valeurs, domaine `temporisation` à 3. Une autre proposition du même jour (« au plus k joueurs au ballon ») peut aussi ajouter des valeurs : recompter après les deux. **Reportées le 2026-12-12 (acceptées par le CTO, à coder à la tâche 2.2, étape 3)** : `chasse.k_interception` (joueurs, entier de 1 à 10 ; départ 1, en attente du choix de Raphaël, point 42) et `controle.rayon_surpris` (m, de 0 à `controle.rayon` ; départ 0,4). Une fois codées : **194 valeurs**, domaine `chasse` à 3, domaine `controle` à une de plus ; **196** avec les deux `temporisation.*`. Unité nouvelle : « joueurs ». **2026-12-13 (tâche 2.2e, temps de réaction, à coder)** : `anticipation.reaction_max` retirée, `anticipation.reaction_moyenne` (s, 0,7) et `anticipation.reaction_ecart` (s, 0,1, sans source, point 44) ajoutées, dans cet ordre, à sa place : **197 valeurs** (196 dans `NomsDesReglages.cs` avant la tâche), domaine `anticipation` à 2. **2026-12-13 (tâche 2.2f, le passeur lit la ligne au temps, à coder)** : `passe.marge_ligne` (s, 0,3, sans source, point 45) ajoutée après `passe.couloir_ouvert` : **198 valeurs**, domaine `passe` à 20. `passe.couloir_ouvert` reste (lue par R27 seulement). **2026-12-13 (tâche 2.2g, le contrôle raté devient un geste, à coder)** : sept valeurs retirées (`controle.reussite_base`, `perte_vitesse`, `perte_pression`, `perte_interception`, `perte_rebond`, `gain_technique`, `rebond`) et huit ajoutées à leur place, dans cet ordre après `controle.hauteur_rebond` : `controle.rate_base` (part, 0,005), `facteur_aerien` (part, 5), `hausse_vitesse` (part par m/s, 0,25), `hausse_pression` (part, 2), `rate_surpris` (part, 0,5), `part_technique` (part, 0,5), `vitesse_gardee` (part, 0,3), `deviation` (degrés, 30) ; les six dernières sans source, point 46 : **199 valeurs**, domaine `controle` à 15 (il en comptait 14 depuis `controle.rayon_surpris` ; le tableau disait encore 13). Aucune unité nouvelle.

| Domaine | Nombre | Domaine | Nombre | Domaine | Nombre |
|---|---|---|---|---|---|
| `match` | 1 | `valeur` | 3 | `degagement` | 4 |
| `bornes` | 2 | `pression` | 1 | `dribble` | 6 |
| `deplacement` | **7** | `decision` | 7 | `anticipation` | **2** |
| `ballon` | **9** | `passe` | **20** | `chasse` | **2** |
| `phase` | 2 | `execution` | 3 | `remise` | **3** |
| `ligne` | 1 | `tir` | **22** | `gardien_provisoire` | **9** |
| `bloc` | 3 | `centre` | 8 | `defense` | 14 |
| `progression` | 1 | `conduite` | 7 | `marquage` | 3 |
| `placement` | 7 | `temporisation` | 1 | `tacle` | 3 |
| `controle` | **15** | `vision` | 4 | `faute` | 5 |
| `duel_sol` | 10 | `duel_aerien` | **8** | `hors_terrain` | **2** |
| `engagement` | **1** | | | | |

Les quatre valeurs ajoutées à la reprise (en gras dans le tableau, de 179 à 183) : `remise.allure` (R66), `gardien_provisoire.allure` (R68), `tir.eventail_contre` (R55), `duel_aerien.base` (R85). Aucune valeur de départ n'a changé. `ligne.tolerance` sert maintenant à deux règles : R22 et R90. Les trois valeurs ajoutées à la retouche du 2026-12-10 (de 183 à 186), toutes pour R8 `[AV 24]` : `deplacement.part_demarrage` (part), `deplacement.part_freinage` (part), `deplacement.vitesse_arret_net` (m/s).

**Proposées le 2026-12-13 par `design-tactique` (principes de l'étape 2, R97 à R113), non comptées** tant qu'elles ne sont ni validées ni codées ; leurs valeurs de départ et leurs unités sont dans le tableau de la spécification, toutes sans source. Neuf `axe.*` (domaine nouveau : `marge_entree`, `recul_max`, `distance_danger`, `part_interieur`, `part_resserrement`, `rayon_fermeture`, `nombre_fermeurs`, `part_cone`, `distance_couverture`) ; `retard.distance_couverture` et `retour.marge` (deux domaines nouveaux, R102, R103) ; `lecture.ecart_evident`, `lecture.bruit`, `lecture.chance_intuition` (domaine nouveau, R104) ; `compensation.marge` (domaine nouveau, R106) ; `duel_aerien.distance_degagement` (R111 ; domaine `duel_aerien` à 9). Si toutes sont retenues : seize valeurs et cinq domaines de plus (`axe`, `retard`, `retour`, `lecture`, `compensation`). R113 n'en ajoute aucune. **Retouche de l'axe du 2026-12-14** : une valeur de plus, `axe.part_prise` (part, départ 0,5, sans source, point 91 ; R101, les preneurs) ; aucun champ dans l'état ni dans la photo (le rôle « preneur » se recalcule à chaque pas), aucun motif nouveau. À recompter au code de chaque tâche, comme pour les précédentes.

**Codées le 2026-12-20 (chantier 1, pressing sur la passe, R126 à R130), comptées** : `declenchement.demi_angle` (degrés, de 0 à 90 ; départ 45 ; R127, Σ2 et Σ3), `declenchement.rayon_soutien` (m, plus de 0 ; départ 10 ; R127, Σ4), `designation.marge_maintien` (m, 0 ou plus ; départ 1 ; R129). Toutes sans source (points C1-5, C1-6, C1-11 de `04-chantier-1-pressing-sur-la-passe.md`). Deux domaines nouveaux, `declenchement` (2 valeurs) et `designation` (1 valeur). Le fichier `jeu/donnees/reglages/agents.json` compte **228 valeurs** (225 avant) ; empreinte des réglages rendue par le code : `831f.a565.a734` (`3158.e5ea.c728` avant). Elles sont lues même règles éteintes (l'en-tête du journal garde `reglages_moteur_non_lus` vide). Aucune unité nouvelle. Interrupteurs (`regles_allumees`, hors du fichier de réglages) : `pression_sur_la_passe` (R126), `declencheurs_de_pression` (R127), `sortant_engage` (R128), `marge_de_maintien` (R129), `fuite_seule` (R130).

**Codées le 2026-12-21 (chantier 2, le tir et le gardien, R131 à R139), comptées** ; valeurs, unités et contrôles dans le tableau de `01-etapes-1-2.md` et dans la section 3 de `05-chantier-2-tir-et-gardien.md`. **29 valeurs** : 15 dans `tir` (`vitesse_ref`, `sigma_h_ref`, `sigma_v_ref`, `exposant_h`, `exposant_v`, `facteur_cou_de_pied`, `part_vitesse_interieur`, `pied_faible_h`, `pied_faible_v`, `marge_min`, `nombre_de_points`, `part_vitesse_basse`, `part_vitesse_moyenne`, `part_vitesse_haute`, `bonus_tirs_de_loin`) et 14 dans un **domaine nouveau `gardien`**, distinct de `gardien_provisoire` (`reaction_lente`, `reaction_vive`, `plongeon_lent`, `plongeon_vif`, `part_envergure`, `deplacement_plongeon`, `part_extension`, `hauteur_centre`, `hauteur_centre_basse`, `vitesse_laterale`, `avancee_tir`, `avancee_loin`, `distance_loin`, `distance_fermeture`). **La liste `tir.parts_de_vitesse` de la spécification est écrite en trois valeurs** : `tir.part_vitesse_basse`, `tir.part_vitesse_moyenne`, `tir.part_vitesse_haute` (0,6 ; 0,8 ; 1) : le fichier n'a pas de liste, et un nom de réglage ne porte pas de chiffre (d'où 29 et non 27 ; `05-chantier-2-tir-et-gardien.md` et `01-etapes-1-2.md` disent encore `parts_de_vitesse`, à mettre d'accord par `design-tactique`). `tir.nombre_de_points` : entier ≥ 2. Le fichier `jeu/donnees/reglages/agents.json` compte **257 valeurs** (228 avant) ; empreinte des réglages rendue par le code : `c3e5.2fd9.1090` (`831f.a565.a734` avant). Elles sont lues même règles éteintes (l'en-tête du journal garde `reglages_moteur_non_lus` vide). Les valeurs de R40 à R42, R68, R69, R73 restent chargées (état éteint). Aucune unité nouvelle. Interrupteurs (`regles_allumees`, hors du fichier de réglages) : `dispersion_du_tir` (R131), `pied_du_tir` (R132), `chance_du_tir_unique` (R133), `choix_de_la_visee` (R134), `arret_du_gardien` (R135), `gardien_bissectrice` (R136), `gardien_monte` (R137), `gardien_sort_ou_tient` (R138), `gardien_attributs_de_course` (R139). Vocabulaire de situation ajouté : un `TIRER` forcé dont `vise_but` vaut `null` laisse le tireur choisir son point et sa force (S83) ; un `TIRER` forcé peut porter `vitesse` et `pied_du_tir`.

**Codées le 2026-12-21 (chantier 3, la valeur du jeu, R140 à R148 ; éteint par défaut), comptées : 260 valeurs dans `agents.json`** ; valeurs, unités et contrôles dans la section 3 de `06-chantier-3-valeur-du-jeu.md` et dans le tableau de `01-etapes-1-2.md`. **3 valeurs, 2 domaines nouveaux** : `menace.max` (probabilité, 0,0625 ; > `valeur.plancher`, ≤ 1), `menace.points_de_tir` (nombre, entier ≥ 1 ; 3), `course.distance_arret` (m, 0 à `tir.distance_max` ; 11). Le fichier en compte donc **260**. L'échelle e = `menace.max` / `valeur.max` est calculée, jamais lue dans le fichier. **Douze valeurs existantes changent d'unité quand R140 est allumée** (elles sont multipliées par e, pas récrites) : `decision.bruit`, `decision.bruit_pression`, `decision.bonus_longueur`, `tir.bonus_role`, `tir.bonus_tirs_de_loin`, `centre.bonus_role`, `conduite.bonus_role`, `dribble.bonus_role`, `degagement.note`, `temporisation.usure`, `lecture.ecart_evident`, `lecture.bruit`. Unité nouvelle : « probabilité » (de but), que prennent toutes les notes du porteur R140 allumée ; « note » reste l'unité écrite dans le fichier. Interrupteurs (`regles_allumees`) : `unite_de_but` (R140, exige `chance_du_tir_unique`), `lieu_lit_la_defense` (R141), `course_libre` (R142), `perte_lue` (R143), `attente_du_demarquage` (R144), `dribble_comme_le_duel` (R145), `centre_aile_libre` (R146), `conduite_le_long_de_l_aile` (R147), `sans_tir_de_repli` (R148, exige R140 et R141). Option nouvelle du porteur : `conduite_aile` (liste des options de R32). Aucun champ du journal, aucun champ d'état : tout se recalcule à chaque décision sur la photo.

**Codées le 2026-12-21 (chantier 4, la défense collective, R149 à R157 ; éteint par défaut), comptées : 262 valeurs dans `agents.json`** ; valeurs et contrôles dans la section 4 de `07-chantier-4-defense-collective.md` et dans le tableau de `01-etapes-1-2.md`. **2 valeurs** : `ligne.ecart_recul` (m, 8, ≥ 0 ; R151 et R156 ; domaine `ligne` de 2 à 3 avec `ligne.intervalle_max`) et `corps.rayon` (m, 0,5, > 0 ; R155 ; **domaine nouveau `corps`**, proposé par la relecture, À VALIDER : sans accord, R155 lit `tir.rayon_contre` et aucun domaine ne s'ajoute). Codées toutes deux : **262 valeurs**. Aucune unité nouvelle. Interrupteurs (`regles_allumees`) : `menace_sans_ballon` (R149), `bloc_qui_glisse` (R150), `ligne_qui_recule` (R151), `engagement_couvert` (R152), `couvreur_premier_arrive` (R153), `resserrement_en_zone` (R154), `corps_qui_bloque` (R155), `defense_projetee` (R156, sans effet sans R141), `gardien_entre_ses_poteaux` (R157, sans effet sans R136). Option de match `--avec-defense-collective` (les neuf, plus R116 à R125 ; refusée sans `--avec-pressing-sur-la-passe`). Motif nouveau `engagement` et champ `bloquee_par` de `conduite` : sections 6.4 et 7. Aucun champ d'état : R149 à R154 se recalculent à chaque pas sur la photo (le preneur de R149 garde le numéro de sa menace dans `Garde`, déjà lu par R104).

**Codées le 2026-12-21 (lot de corrections du diagnostic, R158 à R163 ; éteint par défaut), comptées : 268 valeurs dans `agents.json`** ; valeurs, sources et contrôles dans la section 4 de `08-lot-de-corrections-du-diagnostic.md` et dans le tableau de `01-etapes-1-2.md`. **6 valeurs, aucun domaine nouveau** : `tir.montee_ref` (degrés, 0,91, ≥ 0 ; R159), `gardien.depart_anticipe` (secondes, 0,22, ≥ 0 ; R162), `gardien.lecture_lente` (probabilité, 0,66, de 0,5 à 1 ; R162), `gardien.lecture_vive` (probabilité, 0,76, ≥ `lecture_lente`, ≤ 1 ; R162), `gardien.avancee_max_tir` (mètres, 5,5, ≥ `gardien.avancee_tir` ; R163), `designation.marge_relais` (pas, 5, entier ≥ 0 ; R161). Lues même règles éteintes (aucune n'est « non lue »). Interrupteurs (`regles_allumees`) : `portee_du_gardien_estimee` (R158, sans effet sans R133 et R135), `frappe_qui_monte` (R159, sans effet sans R131), `fermeture_du_porteur_libre` (R160 ; son point 4 sans effet sans R151), `sortie_gardee` (R161, sans effet sans R115), `gardien_qui_anticipe` (R162, sans effet sans R135 : aucun tirage), `gardien_ferme_l_angle` (R163, sans effet sans R157, elle-même sans effet sans R136). Option de match `--avec-corrections-du-diagnostic` (R158, R159, R160, R162 et R163 ; refusée sans les quatre options des chantiers 1 à 4 ; acceptée par `match`, `rejouer` et `lot --differencie`). **Option à part `--avec-sortie-gardee`** (R161 seule, en plus ; refusée sans `--avec-corrections-du-diagnostic` ; acceptée par les trois mêmes commandes) : R161 est sortie du groupe le 2026-12-21 : codée à la lettre, elle ne tient pas son critère (les allers-retours de désignation montent de 72,4 à 1043,5 par match sur le lot différencié de 20 graines) ; cause : 1086,1 remplacements par match d'un désigné dépassé par un autre dépassé ; règle à récrire, code gardé. Champ `lecture` de `tir` et paramètre `lecture_du_gardien` du geste TIRER : sections 6.4 et 7. **Un tirage de plus** sur le flux `physique`, R162 et R135 allumées : un nombre uniforme par geste TIRER, juste après z1 et z2, quelle que soit l'issue du tir. Aucun champ d'état, aucun motif nouveau : la désignation de rang 3 (R160) s'écrit avec l'option `cadrage` et le motif `cadrage` existants.

**Codées le 2026-12-21 (lot « valeur de la possession », R164 à R169 ; éteint par défaut), comptées : 270 valeurs dans `agents.json`** ; valeurs, justifications et contrôles dans la section 3 de `09-lot-valeur-de-la-possession.md` et dans le tableau de `01-etapes-1-2.md`. **2 valeurs, 1 domaine nouveau (`possession`)** : `possession.passes_suivantes` (passes, 1, entier de 0 à 2 ; R164) et `tir.part_reprise` (part, 0,15, de 0 à 1 ; R168). Lues même règles éteintes. Unité nouvelle : « passes ». Interrupteurs (`regles_allumees`) : `possession_a_plusieurs_coups` (R164, sans effet sans R141), `meme_tir_partout` (R165, sans effet sans R141 et R133), `conduite_comme_le_duel` (R166, sans effet sans R140), `attente_comme_le_duel` (R167, sans effet sans R141), `tir_consomme_la_possession` (R168, sans effet sans R140), `attente_sans_le_meme_tir` (R169, sans effet sans R141). *Tel que codé* : les notes du porteur portent en plus `v0`, `suite`, `suite_de` (R164) et, pour les conduites et la temporisation, `presseur_du_duel`, `contact`, `pdef`, `perte` (R166, R167) ; compteurs hors journal `possession.*` (bloc « Valeur de la possession » des commandes `match` et `lot --differencie`). Aucun champ du journal ni d'état, aucun tirage de plus.

**Codée le 2026-12-23 (lot 14b, étalonnage de la précision ; éteint par défaut), comptée : 272 valeurs dans `agents.json`** (270, plus `appel.course_max` du lot 12, plus celle-ci). **1 valeur, aucun domaine nouveau** : `tir.coefficient_dispersion_match` (sans unité, 4, > 0 ; refusée sinon). Son `mecanisme` commence par « ÉTALONNÉ sur la part de tirs cadrés réelle, pas sur les buts, valeur sans source publiée » : c'est la seule valeur du fichier fixée d'après une mesure du moteur (décision de Raphaël du 2026-12-23), par la recherche gardée dans `moteur-de-match/calculs/etalonnage_de_la_precision/`. Elle multiplie les deux écarts-types de R131 ; valeur, recherche et contrôle dans le tableau de `01-etapes-1-2.md` et dans `jeu/LISEZMOI.md`, « Le lot 14b ».

**Codées le 2026-12-23 (lot 15, coups de pied arrêtés et cartons, R202 à R211 ; éteint par défaut), comptées : 280 valeurs dans `agents.json`** (272, plus huit) ; valeurs et justifications dans la section 4 de `15-lot-coups-de-pied-arretes-et-cartons.md`. `penalty.part_gauche` (part, 0,42) et `penalty.part_centre` (part, 0,25 ; la droite vaut le reste, leur somme ne dépasse pas 1) ; `remise.marge_surface` (m, 0,5, ≥ 0) ; `remise.attente_max` (pas, 300, entier, au moins `remise.delai`) ; `arret.part_vitesse` (part, 0,4, de 0 à 1) ; `tete_but.vitesse` (m/s, 15, > 0, provisoire) ; `tete_but.facteur_dispersion` (facteur, 1, ≥ 1) ; `mur.ecartement` (m, 0,5, > 0). Lues même règles éteintes, refusées hors de leurs bornes.

Unités employées : pas, m, m/s, m/s², s, degrés, nombre, joueurs, passes (`possession.passes_suivantes`), « part » (nombre sans unité), « part par m », « part par m/s », « note » (unité de la note d'une option), « note par m », « points d'attribut » (`gardien_provisoire.niveau`, de 0 à 100).

### 4.7 Situation de test

Dossier prévu par le plan technique : `jeu/tests/situations/`. La spécification en nomme **42** (S01 à S42 ; S40 `temporisation`, S41 `exemple-1` et S42 `exemple-2` ajoutées à la reprise). Chacune a maintenant sa mise en place chiffrée (« Mise en place détaillée des situations ») : terrain, coordonnées en (u ; v) dans le repère de l'équipe A, attributs, réglages, durée en pas, graines (la graine 1, ou les graines 1 à 20).

Ce qu'une situation doit pouvoir imposer (demande 4, précisée à la reprise). Ce sont des mots de la spécification, pas encore des champs :

| Mot | Sens |
|---|---|
| terrain réduit | Dimensions déclarées par la situation (S01, S02 seulement) |
| effectif | Seuls les joueurs nommés sont sur le terrain |
| « figé » | Ne décide rien, ne bouge pas, ne tente aucun geste ; compte dans les calculs des autres. Un porteur figé garde le ballon |
| « posté en P » | Sa position de photo est remplacée par le point P, où il se trouve au pas 0 |
| cible et allure imposées | S01. Le joueur porte le motif `impose` (R87), comme un joueur « déplacé par la situation » |
| « porteur » | Tient le ballon au pas 0 ; son équipe est en possession |
| possession imposée sans porteur | S04 |
| « forcé » | Premier geste imposé au pas 0, avec ses paramètres (point visé, vitesse de départ, partenaire visé ou non) |
| « sans erreur » | Les tirages d'exécution de ce geste valent 0 |
| « tirages imposés » | La situation donne z1 et z2 (S42) |
| « tirages du premier contrôle » | **Ajout de la Technique, tâche 2.2g (2026-12-13), à valider par Raphaël.** Clé facultative `tirages_du_premier_controle` du fichier d'une situation : [U, z], U de 0 à 1 (le contrôle est réussi si U < 1 − q, R59), z de −3 à +3 (déviation du ballon raté). Ils remplacent les tirages du premier contrôle avec tirage de la situation (S23 : [0,99 ; 1]) ; refusés hors de ces plages |
| « tirages de lecture imposés » | **Proposition de `design-technique` (2026-12-15, S56, variante `s56-part`, point 99), nom à confirmer par la Technique.** Clé facultative `tirages_de_lecture` du fichier d'une situation : une liste d'objets `{"joueur": {"equipe", "numero"}, "pas": L, "receveur": numéro de X, "u_passe": U, "u_autres": U, "u_intuition": U}`. À la lecture de R104 du pas L, si ce joueur est candidat pour X, ses tirages ne sont pas pris dans le flux `decision` : U_o de la passe au sol vers X = `u_passe`, toute autre U_o = `u_autres`, U_i = `u_intuition` ; rien n'est tiré pour lui à cette lecture (comme les tirages imposés d'un duel). S'il n'est pas candidat à ce pas, les valeurs ne servent pas (le test de la situation le voit : aucun événement `anticipation`). Refusé avant le match : U hors de 0 à 1 (bornes comprises), L inférieur à 1, joueur absent, deux objets pour le même joueur et le même pas. `s56-part` : B5, pas 1, receveur 10, 0,999 ; 0 ; 0,999 |
| « forcé puis figé » | S03 |
| « déplacé par la situation » | Position imposée à chaque pas ; ne décide rien, garde le ballon s'il l'a |
| ballon déplacé par la situation | S04 |
| ballon mort imposé au pas 0, avec sa remise | S14 |
| « sans bruit de décision » | `qualite_decision` et `sang_froid` du porteur à 100 : pas un champ, un choix d'attributs |

Ajouts du 2026-12-11 pour l'étape 2 (relecture de la tâche 2.0a ; spécification, « Vocabulaire ajouté pour les gestes forcés de l'étape 2 » ; lus et transportés dès la tâche 2.1, employés à la tâche 2.3a) :

| Mot | Sens |
|---|---|
| `TACLER` « forcé » | Paramètres : l'adversaire visé, et `agressivite` (entier, cran de 1 à 5 ; 5.1) |
| `DRIBBLER` « forcé » | Paramètre : l'adversaire visé |
| « tirages imposés » d'un duel | Des nombres entre 0 et 1, bornes comprises : ce sont des tirages uniformes U, pas des z comme en S42. Deux pour `TACLER`, dans l'ordre : U du flux `arbitre` (faute, R82), puis U du flux `physique` (duel, R83). Un pour `DRIBBLER` : U du flux `physique` (R83). La Physique emploie la valeur imposée au lieu de tirer, et ne tire rien dans le flux pour elle |
| « déplacé par la situation », fin du statut | Le statut cesse au premier duel où le joueur est engagé : il redevient un joueur ordinaire (précision sous R84 ; tâche 2.3a). Tant qu'il dure, la vitesse du joueur dans l'état est celle de son déplacement (5) |
| Situations à geste forcé de l'étape 2 | `s31-force` (variante `s31-force-gagne`), `s33-force` (variante `s33-force-perdu`), `s34-force`, `s34-force-surface`. Elles s'ajoutent aux 42 |
| `sans_erreur` sur un duel forcé | **Refusé** (choix du code de la tâche 2.1, accepté par le CTO le 2026-12-11). La valeur `sans_erreur` du champ `erreur` d'un geste forcé n'est admise que pour une frappe (`PASSER`, `CENTRER`, `DEGAGER`, `TIRER`). Sur `TACLER` ou `DRIBBLER`, la lecture du fichier s'arrête avec un message : un duel n'a pas d'erreur d'exécution, son hasard se fixe par les « tirages imposés » |
| « frappe en cours » au départ | **Ajout de la Technique, chantier 5 (2026-12-21, S118, S119, S121), à valider par Raphaël.** Clé facultative `frappe_en_cours` du fichier d'une situation : `{"passeur": {"equipe", "numero"}, "vise": numéro ou null}`. Le ballon, « libre » et en vol au pas 0, est une passe de ce joueur, déjà partie : sa ligne `passe` porte le pas 0, elle vise la place du partenaire nommé (ou personne), et **les réactions sont écoulées pour tous** (chacun peut courir vers elle dès le premier pas). Refusée : ballon non « libre », passeur non posé, visé non posé dans l'équipe du passeur, visé = passeur |
| « tirages du premier duel aérien » | **Ajout de la Technique, chantier 5 (2026-12-21, S121), à valider par Raphaël.** Clé facultative `tirages_du_premier_duel_aerien` : `{"u_physique": U, "u_arbitre": U ou null, "z": z ou null}`, dans l'ordre de R173 : U du gagnant (R85 ; le joueur de A gagne si U est sous sa chance), U de la faute (lu seulement si `faute_aerienne` est allumée), z de la direction de la tête (de −3 à +3). `null` : le tirage est pris dans son flux. Un tirage imposé n'est pas pris dans son flux. Valent pour le premier duel aérien de la situation seulement |
| `DRIBBLER` « forcé », deux tirages | Chantier 5 (R172, point 2). Avec la règle `faute_sur_dribble` dans `regles_allumees`, les « tirages imposés » d'un `DRIBBLER` sont **deux** nombres : U du flux `arbitre` (faute), puis U du flux `physique` (duel). Un seul est refusé ; sans la règle, deux sont refusés (un seul, comme avant) |
| S39 | Ce n'est pas un fichier de situation : c'est une manœuvre sur le match de graine 42 (deux tactiques, même empreinte). Aucun fichier `s39` n'est attendu dans `jeu/donnees/situations/` |

**Aucun champ de fichier n'est encore nommé : À PRÉCISER avec la Technique** (demande 4).

## 5. Ce que le moteur retient d'un pas à l'autre

La spécification ne nomme pas ces champs, sauf ceux qu'elle demande dans les lignes `trame` (demande 3 à la Technique). Les autres sont listés en mots, pour que le développeur n'en oublie pas ; leur nom dans le code revient à la Technique. L'ordre des huit opérations d'un pas est dans R1.

| Objet | Ce que les lignes `trame` doivent porter (demande 3) | Ce que les règles obligent en plus à retenir |
|---|---|---|
| Ballon | Position au sol, hauteur, état (`tenu`, `libre`, `mort`), numéro du porteur | Vitesse ; nombre de retombées (R14) ; dernier joueur à l'avoir touché et depuis combien de pas (R58, R60, R64) ; s'il s'agit d'un tir (R58, R70) ; pour un tir : la position du gardien au pas de la frappe (R69) et le point `franchit` (R54) ; partenaire visé (R57) ; joueurs signalés hors-jeu et leur position au pas de la frappe (R62, R65) ; événement à issue différée en cours (R60). Depuis le 2026-12-11, pour un ballon `mort` : sa vitesse horizontale et verticale (il continue sa course, R91) ; s'il a « buté » contre la limite ou le filet (R91, R92) ; s'il est dans le filet (R92) ; s'il est porté, et par qui (R93) ; si le renvoi du gardien est parti (R94) |
| Joueur | Position réelle (jamais la position visée), motif, geste tenté | Vitesse ; cible et allure (R8) ; délais en cours : réaction (R57), contrôle raté (R58), élimination (R84), duel récent (R84), prochaine décision (R31) ; lieu où il a obtenu le ballon (R31) ; conduite en cours : lieu et pas de sa première décision `CONDUIRE` (R61) |
| Équipe | — | En possession ou non (R17) ; phase (R18) ; ligne défensive et meneur (R22), ligne du milieu (R90), calculés au coup d'envoi ; défenseur désigné et place qu'il a quittée (R75, R79) ; joueur qui tient lieu de porteur après un contrôle raté (R75) ; sens d'attaque (R5) |
| Match | — | Période ; compteur de ballon en jeu (R4) ; remise en attente : sorte, lieu, équipe, tireur (R65), cause du ballon mort et pas où il a été déclaré (R67, R95) ; le lieu doit être lisible par la Décision, qui ne peut plus le déduire de la position du ballon (R66) |
| Hasard | — | Trois flux : `decision`, `physique`, `arbitre` (R3) |

R8, récrite à la retouche du 2026-12-10 (`[AV 21]` tranché par Raphaël : arrêt net sur la cible ; `[AV 24]` pour le profil et ses valeurs), ne demande aucun champ de plus à retenir : elle se calcule avec la vitesse du joueur, sa distance à la cible, sa vitesse et son accélération maximales, déjà connues, et trois valeurs de réglage nouvelles (4.6). Le déplacement d'un joueur doit en revanche pouvoir dire « sans freinage » (course au ballon, R57) : ce champ de la liste d'actions revient à la Technique. Depuis le 2026-12-11 (précision sous R57, tâche 2.1c), il n'est vrai que pour un ballon au sol : vers le point de chute d'un ballon en l'air, le joueur freine. Aucun champ de plus. **Variante proposée le 2026-12-11, en attente de Raphaël** (sous R57 ; tâche 2.1d s'il répond B) : elle demande un champ de plus par joueur, le « choix de course au ballon en l'air » (5.1) ; « sans freinage » redeviendrait vrai vers un ballon en l'air quand ce choix vaut `attaque`. **Variante 2.1e (2026-12-12, sous R57)** : vers un ballon au sol en mouvement, « sans freinage » n'est vrai que si le choix vaut `attaque`. Vers un ballon à l'arrêt ou un point d'arrêt, il est faux. Elle demande un champ de plus (le pas où le ballon atteint le point d'accès, 5.1) et une valeur de réglage, `chasse.marge_attente` (0,1 s, en secondes, de 0 à 1). Le « temps lancé » ne demande aucun champ : il se calcule sur une copie du joueur.

### 5.1 Ajouts de l'étape 2 (2026-12-11, relecture de la tâche 2.0a)

Ce que la défense et les duels obligent à retenir en plus. Les noms dans le code reviennent à la Technique (tâche 2.1) ; ici, le contenu, le type et la plage. **À la tâche 2.1, ces champs existent et la photo les lit, mais aucune règle ne les lit encore.**

| Objet | Champ, en mots | Type | Plage | Règle |
|---|---|---|---|---|
| Équipe | Défenseur désigné | entier ou vide | Numéro d'un joueur de champ de l'équipe ; vide si personne n'est désigné | R75 |
| Équipe | Pas de sa désignation | entier ou vide | 1 et plus ; vide sans défenseur désigné | R75 (refaite tous les `defense.periode` pas) |
| Équipe | Son option | texte ou vide | `cadrage`, `coupe_ligne`, `pressing` : les trois motifs de même nom (section 7) | R76 |
| Équipe | Partenaire X d'une coupe | entier ou vide | Numéro d'un adversaire (un partenaire du porteur) ; rempli seulement si l'option est `coupe_ligne` | R76 |
| Équipe | Porteur vu à la désignation | objet joueur ou vide | `{"equipe", "numero"}` (6.3) | R75 |
| Équipe | « Déclenchement » de sa désignation **(2026-12-20, chantier 1, codé, éteint par défaut)** | texte ou vide | `ferme`, `presse` ; vide pour toute désignation qui ne vient pas de R126 et de ses suites (même porteur, même désigné), et toujours vide si R127 est éteinte. Dans l'état et dans la photo (`Declenchement`), **jamais au journal**. Une fois `presse`, il ne revient pas à `ferme`. Pendant le trajet d'une passe, le « porteur vu à la désignation » est le receveur visé | R126, R127 |
| Joueur | « Éliminé jusqu'au pas » | entier ou vide | Un pas ; borne comprise : c'est le dernier pas de l'élimination, pas du duel + `duel_sol.duree_elimination` − 1 ; il redécide au pas suivant (`s31-force` : éliminé des pas 1 à 10, valeur 10, il redécide au pas 11). **Confirmé le 2026-12-11** : c'est ce que le code de la tâche 2.1 a retenu, accepté par le CTO, et ce que compte `calculs/defense.py` | R84, `duel_sol.duree_elimination` |
| Joueur | « Choix de course au ballon » (ballon en l'air depuis 2.1d ; **étendu au ballon au sol en mouvement le 2026-12-12, variante 2.1e, à coder**) | texte ou vide | `attend` (freinage de R8) ou `attaque` (sans freinage). Il est vide quand R57 ne l'envoie pas vers un point d'accès, ou qu'il court vers un ballon à l'arrêt (toujours avec freinage). Il est fixé au pas où le joueur prend son point d'accès, et gardé jusqu'à un nouveau point d'accès (quatre cas, sous R57). Ni la Décision ni le journal ne le lisent | R57, variantes 2.1d et 2.1e ; `chasse.marge_attente` |
| Joueur | « Pas où le ballon atteint son point d'accès » **(2026-12-12, variante 2.1e, à coder)** | entier ou vide | Un pas du match, retenu au pas du choix ; rempli seulement pour un ballon au sol en mouvement. Il sert au déclencheur « en retard » (d) | R57, variante 2.1e |
| Joueur | « Début du segment du ballon avant son point d'accès » **(2026-12-12, retouche de 2.1e, à coder)** | point (x ; y) ou vide | Le point où est le ballon un pas avant d'atteindre le point d'accès (Q_{k−1}, ou la position du ballon dans l'état du pas si k = 1). Retenu au pas du choix, avec le pas ci-dessus ; vide dans les mêmes cas. Il sert au test « là en attaque » du déclencheur (d), qui est le test de contact de R58 | R57, variante 2.1e retouchée |
| Joueur | « Pas du dernier duel au sol » | entier ou vide | Un pas | R84 (délai avant un nouveau duel) |
| Joueur | Vitesse d'un joueur « déplacé par la situation » | deux nombres, m/s | Celle de son déplacement imposé, pas zéro | R83 (écart de vitesse), 4.7 |
| Joueur | « Pas où il a obtenu le ballon » **(2026-12-12, proposition, point 41 ; à coder)** | entier ou vide | Un pas du match ; rempli tant qu'il tient le ballon sans interruption, remplacé quand un autre l'obtient ou que le ballon cesse d'être `tenu` | R31 (précision), usure de la temporisation sous R45 ; critère « porteur bloqué » du lot |
| Match | Joueur qui a raté le dernier contrôle | objet joueur ou vide | Rempli tant que personne n'a touché le ballon depuis ce contrôle raté | R75 (il tient lieu de porteur) |

Ces lignes précisent, sans les remplacer, les mots « élimination », « duel récent », « défenseur désigné » et « joueur qui tient lieu de porteur » du tableau ci-dessus.

**Paramètre du geste `TACLER`** (liste d'actions) : l'adversaire visé, et `agressivite`, entier de 1 à 5. C'est un cran : R80 calcule A entre −1 et +1, et le geste porte cran = 3 + 2 × A. Hors de 1 à 5, le geste est refusé et compté (`ControleDesActions`). `DRIBBLER` porte l'adversaire visé. `DISPUTER_DE_LA_TETE` ne porte rien et n'est écrit que par la Physique (R85).

### 5.2 Ajouts des principes de l'étape 2 (2026-12-13, R102 à R113, relectures des tours 1 et 2)

**Rien n'est codé.** Ce que les règles R102 à R113 obligent à retenir d'un pas à l'autre, ou à montrer dans la photo. Les noms dans le code reviennent à la Technique. R97 à R101, R107 et R113 ne demandent aucun champ : elles se recalculent à chaque pas sur l'état du pas. **R106 non plus depuis le 2026-12-15** (cas (e) sans mémoire, lecture B) : la ligne « le défenseur désigné était-il dépassé au pas de sa désignation » est retirée ; « son couvreur » se lit au motif `couverture` de l'état du pas.

| Objet | Champ, en mots | Type | Plage | Écrit par, lu par | Règle |
|---|---|---|---|---|---|
| Joueur | « En retour » : le porteur qui l'a battu | objet joueur ou vide | `{"equipe", "numero"}` ; vide hors retour | Posé par la Physique au pas du duel perdu ; lu et levé par la Décision | R103 |
| Joueur | « En anticipation » : porteur P, receveur X, point de coupe C, cause, pas L | deux objets joueur, un point `[x, y]`, un texte, un entier ; ou vide | Cause : `evidente`, `intuition` ; L : un pas du match | Posé et levé par la Décision ; lu par la Physique (reste de réaction nul, R105) | R104, R105 |
| Match | « Ballon disputé » : pour chaque équipe, le joueur que R57 a choisi et son point d'accès (point de tête ou point de chute) | deux fois (objet joueur, point `[x, y]`) ; ou vide | Rempli tant que le ballon est disputé ; vidé au pas où il est joué, contrôlé ou n'est plus disputé | Écrit par la Physique au pas p ; lu par la Décision au pas p + 1 (couverture, R112) | R108, R112 ; **demandé par la relecture du tour 2, non tranché** |
| Joueur | Point de tête gardé | point `[x, y]` ou vide | Même durée de vie que le « choix de course au ballon » de 5.1, avec lequel il se garde | Physique | R108 |

Une situation de test doit en plus pouvoir dire (mots de la spécification, pas encore des champs ; à ajouter à 4.7 quand la Technique les nommera) : « éliminé dès le départ, en retour, battu par tel porteur » (S54, S52) ; « membre de la ligne défensive » et « meneur de la ligne » (S57, variante `ligne`) ; les tirages de lecture imposés d'un défenseur (S56, test de sens 6 ; **forme proposée le 2026-12-15 dans 4.7, `tirages_de_lecture`**) ; une règle éteinte (variantes `sans-anticipation`, `sans-compensation`, `sans-regle`, `sans-retour`) : **hors du fichier de réglages**, forme à fixer par `tech-architecte`.

## 6. La sortie : le journal du match

Enveloppe fixée par le plan technique : un fichier texte, un objet JSON par ligne, quatre sortes de lignes reconnues par leur champ `type` (`entete`, `trame`, `evenement`, `fin`). **Le journal ne contient aucune statistique.**

### 6.1 L'en-tête

Champs du plan technique : `format`, `version_format`, `moteur`, `graine`, `pas_par_seconde`, `terrain`, `equipes` (nom et joueurs avec leur numéro), `fournit`, `reglages_tactiques_non_lus`, `empreintes`.

**`reglages_tactiques_non_lus`** (R88) : liste de textes, triée par ordre alphabétique, sans doublon. Chaque texte est le chemin du réglage à partir de `reglages` (`liens`, `consignes.progression.tempo`, `photos.variantes`). Un réglage `null` n'y figure pas. `photos.positions.1` et `roles.1` y figurent toujours. Un curseur de rôle s'écrit `roles.<rôle>.<curseur>`, sans numéro d'emplacement, une seule fois.

**Champs que la spécification demande d'ajouter** (demandes 12 à 14). Aucun n'est dans le plan 0.3.

| Champ | Où | Type | Contenu | Demande | Sans lui |
|---|---|---|---|---|---|
| `ligne_defensive` | `equipes`, par équipe | liste d'entiers | Numéros des membres de la ligne défensive (R22) | 12 | R22 sans moyen de vérification ; test `SOU-C4a` non calculable |
| `meneur_ligne` | `equipes`, par équipe | entier | Numéro du meneur (R22) | 12 | idem |
| `ligne_du_milieu` | `equipes`, par équipe | liste d'entiers | Numéros des membres de la ligne du milieu (R90) `[AV 20]` | 12 | R90 sans moyen de vérification ; `SOU-C4a` non calculable |
| `gardien` | `equipes`, par équipe | entier | Numéro du gardien | 13 | Les quatre tests `EXE` non calculables |
| `carte_de_valeur` | en-tête | table | Les trois valeurs `valeur.max`, `valeur.portee`, `valeur.plancher` du match. Trois clés, des nombres : `max`, `portee`, `plancher` (demande 14). Présent dans l'en-tête d'un match comme d'une situation (tranché le 2026-12-11 ; l'empreinte du match ne couvre pas l'en-tête) | 14 | Pas de calque « valeur du terrain » (R34) |

### 6.2 Les lignes `trame`

Une par pas, moteur à agents seulement. Le plan technique y met : `pas`, la position du ballon (au sol et en hauteur), la position de chaque joueur. La spécification demande en plus (demande 3) : pour chaque joueur, son motif et le geste tenté ; pour le ballon, son état et le numéro du porteur. La `trame` porte les positions réelles, pas les positions visées. La façon de désigner un joueur dans une trame (équipe et numéro) est à fixer par la Technique.

### 6.3 Les champs communs à tout événement

| Champ | Type | Plage | Origine |
|---|---|---|---|
| `pas` | entier | 0 et plus. Pour un événement à issue différée : le pas de son début | Plan technique |
| `genre` | texte | Un des dix-sept genres de 6.4 | Plan technique |
| `joueur` | entier ou vide | 1 à 99 | Plan technique |
| `position` | point `[x, y]` ou vide | Repère du terrain, au centimètre | Plan technique |
| `issue` | texte | Selon le genre | Plan technique |
| `equipe` | texte ou vide | `A`, `B`. **Toujours l'équipe du `joueur`** quand `joueur` est rempli ; sinon l'événement dit de quelle équipe il s'agit, ou « vide » | Ajout de la spécification. Écrit parmi les champs propres de chacun des dix-sept événements, en attendant d'entrer dans l'enveloppe (demandes 1 et 17) |

**Formes communes** (réponses à P13) :

| Sujet | Forme |
|---|---|
| L'équipe des autres joueurs nommés | `vise` (passe) : la même que `equipe`. `perdue_par` (possession), `perdant` (duel), `victime` (faute) : l'autre équipe. `porteur` et `defenseur` (duel au sol) : toujours d'équipes opposées ; le `porteur` est de l'équipe `equipe` si l'issue est `defenseur_elimine` ou `faute`, de l'autre si elle est `ballon_gagne` |
| Un joueur d'une équipe quelconque (`touche_par`, `contre_par`) | Objet joueur : `{"equipe": "B", "numero": 4}`, ou vide |
| `sens` | Objet à deux champs : `{"A": 1, "B": -1}` |
| `point_vise` | Toujours un point `[x, y]` du terrain |
| `vise_but`, `franchit` | Toujours un point `[y, h]` du repère du but |
| `sorte` | Le champ propre qui distingue deux sortes d'un même genre (`duel`, `remise_en_jeu`). Il remplace `type`, réservé aux lignes du journal |
| Événement à issue différée (`passe`, `centre`, `degagement`, `tir`, `conduite`) | Écrit quand son issue est connue, avec le `pas` de son début et un champ `pas_fin`. Ordre de ces lignes dans le fichier : voir le contrat ci-dessous |

**Ordre des lignes : le journal n'est pas trié par `pas`** (contrat de la spécification, « Sortie : les événements du journal », précisé le 2026-12-10 ; reporté ici le 2026-12-11).

| Ce qui est garanti | Détail |
|---|---|
| Les trames | Elles sont dans l'ordre des pas |
| Une ligne à issue différée | Elle est écrite dans le journal au pas de son issue (`pas_fin`), parmi les lignes de ce pas, mais datée du pas de son début (`pas`). Toujours `pas` ≤ `pas_fin`. On peut donc lire une `passe` de `pas` 1 après une trame de `pas` 12 |
| Les lignes écrites à un même pas | Elles gardent l'ordre voulu par les règles (par exemple `hors_jeu`, `ballon_mort`, `passe`, `possession` : R62 ; ou `duel`, `faute`, `ballon_mort`, `phase` : R82, situation `s34-force`) |
| Qui lit dans l'ordre du temps (visionneuse, mesures) | Il trie : par `pas`, et à `pas` égal dans l'ordre d'écriture |

### 6.4 Les dix-sept événements

« Moteurs » : **Commun** (existe aussi dans le repli par zones, positions à la zone près) ou **Agents** (moteur à agents seulement).

**`debut_de_periode`** — Commun — étape 1 — R5. Au premier pas d'une période, quatre lignes au même pas, dans cet ordre : `debut_de_periode`, `possession` (issue `remise`), `phase`, `remise_en_jeu`.

| Champ | Type | Valeurs |
|---|---|---|
| `joueur`, `position`, `equipe` | vide | — |
| `issue` | texte | `periode_1`, `periode_2` |
| `sens` | objet `{"A": …, "B": …}` | Chaque valeur : +1 (attaque vers les x croissants) ou −1 |
| `engagement` | texte | `A`, `B` |

**`fin_de_periode`** — Commun — étape 1 — R66. Écrit au pas où la période s'arrête, après les issues `sans_suite`, la fin des conduites en cours et le `ballon_mort` (issue `fin_de_periode`).

| Champ | Type | Valeurs |
|---|---|---|
| `joueur`, `position`, `equipe` | vide | — |
| `issue` | texte | `periode_1`, `periode_2` |

**`phase`** — Commun — étape 1 — R18 `[AV]`. Écrit à chaque changement de possession (même si le nom ne change pas), à chaque changement de nom pour l'équipe en possession, à chaque ballon mort et à chaque remise jouée. Pour le ballon mort de fin de période : À PRÉCISER (section 9).

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | vide | — |
| `position` | point | Le ballon |
| `issue` | texte | `relance`, `attaque_placee`, `phase_arretee` : la phase de l'équipe en possession (l'autre est en `bloc_defensif`) |
| `equipe` | texte | L'équipe en possession |

**`possession`** — Commun — étape 1 — R17, R66

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | entier ou vide | Celui qui obtient le ballon ; vide sur une remise |
| `position` | point | Le ballon |
| `issue` | texte | La cause : `interception` (contrôle réussi d'une passe, d'un centre ou d'un dégagement adverse que personne n'avait touché), `tacle` (duel au sol gagné, étape 2), `ballon_libre` (contrôle réussi d'un ballon déjà touché depuis sa frappe), `gardien` (arrêt ou prise du gardien provisoire), `remise` (ballon mort rendu à l'autre équipe ; toujours écrit au coup d'envoi d'une période) |
| `equipe` | texte | L'équipe qui gagne le ballon (celle du `joueur` quand il est rempli) |
| `perdue_par` | entier ou vide | Numéro du dernier porteur de l'autre équipe ; vide au coup d'envoi d'une période |

**`passe`** — Commun, sauf `point_vise` (Agents) — étape 1 — R37, R38, R52, R53, R60

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | entier | Le passeur |
| `position` | point | Le départ |
| `issue` | texte | `recue`, `interceptee`, `contree`, `sortie`, `hors_jeu`, `sans_suite`. `recue` aussi quand le passeur retouche lui-même son ballon (R60) |
| `equipe` | texte | Celle du passeur |
| `vise` | entier ou vide | Numéro du partenaire visé, de la même équipe ; vide si la passe vise un point |
| `point_vise` | point `[x, y]` | Agents seulement |
| `trajectoire` | texte | `sol`, `lobee` |
| `remise` | texte | `non`, `coup_d_envoi`, `touche`, `six_metres`, `coup_franc` ; lot 15 : `corner`, `penalty` |
| `arrivee` | point `[x, y]` | Lieu du premier contact ou de la sortie |
| `touche_par` | objet joueur ou vide | Premier joueur à toucher le ballon ; vide en cas de sortie ou de `sans_suite` |
| `pas_fin` | entier | Pas de l'issue |

**`centre`** — Commun, sauf `point_vise` (Agents) — étape 1 — R43, R53, R60. Comme `passe`, sans `vise` ; `remise` vaut toujours `non`.

**`degagement`** — Commun, sauf `point_vise` (Agents) — étape 1 — R46, R53, R60. Comme `centre` ; `issue` sans `hors_jeu`.

**`controle`** — Agents — étape 1 — R58, R59, R70

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | entier | Celui qui tente |
| `position` | point | Le joueur |
| `issue` | texte | `reussi`, `rate` |
| `equipe` | texte | Celle du joueur |
| `nature` | texte | `reception` (le ballon vient d'un partenaire), `interception` (il vient d'un adversaire, en mouvement), `ballon_libre` (ballon à l'arrêt) |
| `vise` | booléen | **Ajouté le 2026-12-13, tâche 2.2g, à coder (comme les six suivants).** Vrai si le joueur est le partenaire visé de la frappe en cours. Sert à la définition commune de la « réception ratée » (spécification, sous R59) |
| `vitesse` | nombre, m/s | 0 et plus : vitesse horizontale du ballon au contact |
| `hauteur` | nombre, m | 0 à `ballon.hauteur_pied` : hauteur du ballon au contact |
| `pression` | nombre | 0 à 1 : pression de R35 sur le joueur |
| `surprise` | nombre | 0 à 1 : S de R59 (manque de préparation) |
| `chance_rate` | nombre | 0 à 0,95 : q de R59 ; 0 pour un ballon à l'arrêt ou une prise du gardien |
| `cause` | texte | `aucune`, `hauteur`, `vitesse`, `pression`, `surprise` : la cause dominante (règle sous R59). Liste fermée (section 7) |

Nombre de décimales des cinq nombres : à fixer par la Technique, comme pour les autres nombres du journal.

**`conduite`** — Commun — étape 1 — R44, R61. Une seule ligne par conduite, écrite quand elle se termine : au pas où le porteur choisit une autre option, perd le ballon dans un duel, commet ou subit un arrêt du jeu, ou à la fin de la période.

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | entier | Le porteur |
| `position` | point | Le lieu de la première décision `CONDUIRE` |
| `issue` | texte | `terminee` |
| `equipe` | texte | Celle du porteur |
| `arrivee` | point `[x, y]` | Le lieu de la fin |
| `pas_fin` | entier | — |
| `bloquee_par` | entier | **Chantier 4, R155 (codé le 2026-12-21)** : numéro de l'adversaire (équipe opposée à `equipe`) au contact duquel la conduite s'est arrêtée. **Présent seulement R155 allumée et conduite arrêtée** (sinon absent, pour garder l'empreinte éteinte) |

**`tir`** — Commun, sauf `vise_but` et `franchit` (Agents) — étape 1 — R40 à R42, R54 à R56

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | entier | Le tireur |
| `position` | point | Le lieu du tir |
| `issue` | texte | `cadre`, `non_cadre`, `contre`, `sans_suite` (la période se termine pendant le vol) |
| `equipe` | texte | Celle du tireur |
| `vise_but` | point `[y, h]` | Repère du but, y avec le signe de la section 3. Agents seulement. Remplace `point_vise`, qui reste réservé au terrain |
| `franchit` | point `[y, h]` ou vide | Où la trajectoire franchit ou aurait franchi la ligne de but. y sans limite, h à partir de 0. Vide si elle ne coupe jamais le plan de la ligne de but (R54). Agents seulement |
| `contre_par` | objet joueur ou vide | Le contreur |
| `pas_fin` | entier | Pas où le ballon atteint le plan de la ligne de but, ou pas du contre. Pour un tir dont la trajectoire ne coupe jamais ce plan : À PRÉCISER (section 9) |
| `vitesse` | nombre, m/s, au centième | **Chantier 2 (codé le 2026-12-21), écrit seulement R131 allumée.** Vitesse de frappe du geste (sinon v_max). Agents seulement |
| `surface` | texte | **Idem, R131 allumée.** `interieur`, `cou_de_pied` (surface de frappe, pas la surface de réparation). Agents seulement |
| `pied_du_tir` | texte | **Idem, R132 et R131 allumées** (R132 seule ne change rien et n'écrit rien). `fort`, `faible` (le pied utilisé, pas l'attribut `pied`, voir section 8). Agents seulement |
| `p_estime` | nombre, 0 à 1, au millième | **Idem, R133 allumée.** Le p de `ChanceDuTir` pour le point et la vitesse choisis ; **absent** pour un tir forcé par une situation avec son point (il n'a pas été décidé) ; présent si la situation laisse `vise_but` à `null` (S83). Agents seulement |
| `lecture` | texte | **Lot de corrections du diagnostic, R162 (codé le 2026-12-21), écrit seulement R162 et R135 allumées, pour un tir cadré jugé avec une lecture** (un gardien qui décide, le ballon hors de sa portée debout). `bon` : il a lu le bon côté et il est parti `gardien.depart_anticipe` avant la frappe ; `mauvais` : il est parti de l'autre côté. **Absent** sinon (règle éteinte, pas de gardien, gardien figé, ballon sur lui, tir non cadré ou contré), pour garder les empreintes. Agents seulement |

Champs absents quand leur interrupteur est éteint : l'empreinte d'avant ne bouge pas (`05-chantier-2-tir-et-gardien.md`, R131 à R133). `arret` (ci-dessous) ne change pas de forme ; R135 l'écrit au même pas que R69.

**`arret`** — Commun — étape 1 — R69. Dépend du gardien provisoire : hors des tests. Écrit au pas où le ballon atteint le plan de la ligne de but.

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | entier | Le gardien provisoire |
| `position` | point | Le gardien |
| `issue` | texte | `capte` |
| `equipe` | texte | Celle du gardien |

**`but`** — Commun — étape 1 — R64. Hors des tests.

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | entier | Le dernier joueur à avoir touché le ballon |
| `position` | point | Le point de la ligne franchi |
| `issue` | texte | `valide` |
| `equipe` | texte | Celle du `joueur`, comme partout |
| `pour` | texte | `A`, `B` : l'équipe qui marque. Ce n'est pas celle du `joueur` quand un défenseur a touché le ballon en dernier |

**`duel`** — Commun — étape 2 — R81 à R86 `[Q2]`

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | entier | Le vainqueur |
| `position` | point | Le lieu du duel |
| `issue` | texte | Au sol : `ballon_gagne` (le défenseur gagne), `defenseur_elimine` (le porteur gagne), `faute` `[Q1]` (le porteur obtient le coup franc : il est noté vainqueur). Aérien : `tete_gagnee`. **Chantier 5 (2026-12-21, éteint par défaut)** : R172 allumée, l'issue `faute` existe aussi avec le déclencheur `dribble` (avant : seulement avec un tacle) ; R173 allumée, une ligne `duel` aérienne (issue `tete_gagnee`, inchangée) peut être suivie, au même pas, de la ligne de la frappe en cours (`recue` ou `contree`, `touche_par` : le gagnant), d'une ligne `faute` (fautif : le perdant ; victime : le gagnant) et d'une ligne `ballon_mort` (dernier toucheur : la victime), **sans ligne `tete`** |
| `equipe` | texte | Celle du vainqueur |
| `sorte` | texte | `sol`, `aerien` |
| `perdant` | entier | De l'autre équipe |
| `porteur`, `defenseur` | entier ou `null` | Duel au sol : deux numéros ; leur équipe se déduit de l'issue (6.3). Duel aérien : `null` tous les deux. Les deux champs sont toujours écrits, jamais omis (choix du code de la tâche 2.1, accepté par le CTO le 2026-12-11) |
| `declencheur` | texte | `tacle`, `dribble`, `tacle_et_dribble`, `tete` |

**`faute`** — Commun — étape 2 — R82 `[Q1]`. Ne naît que d'un duel qui contient un geste `TACLER`.

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | entier | Le fautif |
| `position` | point | Le lieu |
| `issue` | texte | `coup_franc` |
| `equipe` | texte | Celle du fautif |
| `victime` | entier | De l'autre équipe |

**`hors_jeu`** — Agents — étape 1 — R62 `[AV]`

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | entier | Le joueur signalé |
| `position` | point | Sa position au pas de la frappe |
| `issue` | texte | `coup_franc` |
| `equipe` | texte | Celle du joueur signalé |

**`ballon_mort`** — Commun — étape 1 — R63, R66

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | entier ou vide | Le dernier joueur à avoir touché le ballon ; vide en fin de période |
| `position` | point | Le lieu de la sortie ou de l'infraction |
| `issue` | texte | `touche`, `sortie_de_but`, `but`, `faute` `[Q1]`, `hors_jeu`, `fin_de_periode` |
| `equipe` | texte ou vide | Celle du `joueur` ; vide en fin de période |
| `equipe_remise` | texte ou vide | `A`, `B` ; vide en fin de période |

**`remise_en_jeu`** — Commun — étape 1 — R65, R67 `[Q4]`

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | entier | Le tireur |
| `position` | point | Le ballon |
| `issue` | texte | `jouee` |
| `equipe` | texte | Celle du tireur |
| `sorte` | texte | `coup_d_envoi`, `touche`, `six_metres`, `coup_franc` ; lot 15 : `corner` (R203), `penalty` (R202) |

**Ajouts proposés le 2026-12-13 (principes de l'étape 2 ; rien n'est codé, rien n'est dans le plan technique).** S'ils sont retenus, le journal compte **dix-neuf** genres d'événements au lieu de dix-sept ; le titre de cette section et le champ `genre` de 6.3 seront corrigés au code.

**`tir`, champ de plus** — R113.

| Champ | Type | Valeurs |
|---|---|---|
| `repli` | texte | `oui` : le tir a été retenu par R113 (tir de loin, faute de mieux) ; `non` : retenu par sa note (R49) ou forcé par une situation. Toujours écrit. Agents seulement |

**`anticipation`** — Agents — étape 2 — R104, R105. Une ligne par marque « en anticipation », écrite quand la marque tombe ; datée du pas L de la lecture, avec `pas_fin` (événement à issue différée, contrat de 6.3).

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | entier | Le défenseur qui a anticipé |
| `position` | point | Sa position au pas L |
| `issue` | texte | `juste` (le porteur a frappé une passe au sol vers le receveur lu), `fausse` (la marque est tombée à la fin du pas L + N sans cette passe), `interrompue` (fin sans attendre avant d'avoir été jugée : changement de possession, ballon mort, élimination, **fin de période (2026-12-14 : la marque n'est plus effacée sans événement)** ; hors des parts `juste` et `fausse`). Une marque déjà jugée qui tombe par une fin sans attendre garde `juste` (lecture du 2026-12-14, renvoyée à `design-tactique`). Le nombre de lignes `anticipation` d'un journal égale le nombre de marques posées (test de sens 12) |
| `equipe` | texte | Celle du joueur |
| `receveur` | entier | Numéro du receveur lu X, de l'autre équipe |
| `cause` | texte | `evidente`, `intuition` |
| `point_vise` | point `[x, y]` | Le point de coupe C. **Proposition de la relecture** : sans lui, la course du défenseur ne s'explique pas à l'écran |
| `pas_fin` | entier | Pas où la marque est levée : le premier pas que le joueur rejoue en joueur ordinaire ; la ligne est écrite avec les lignes de ce pas (6.3). `pas` vaut toujours L, donc `pas` < `pas_fin`, sauf fin de période au pas L même. **Précisé le 2026-12-14** (avis du CTO, code de 2.2i) : `fausse` : L + N + 1 (N : pas de réaction du joueur, 6 à 8) ; `juste` : premier pas dont l'état ne montre plus en cours la passe attendue, ou pas de la fin sans attendre survenue après la frappe ; `interrompue` : pas où la fin sans attendre est constatée ; fin de période : le dernier pas de la période. Place de la ligne de fin de période : avant `ballon_mort` (**proposition, à confirmer par `tech-architecte`**) |

**`tete`** — Agents — étape 2 — R86, R109 à R111. Une ligne pour toute tête, avec ou sans duel, écrite au pas du contact. Après un duel aérien, elle suit la ligne `duel` du même pas.

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | entier | Celui qui joue le ballon de la tête |
| `position` | point | La position au sol du ballon au contact (comme `duel`, R85) |
| `issue` | texte | `degagement` (R111), `remise` (R86). La spécification dit « la sorte » : placé ici dans `issue`, champ commun obligatoire, pour ne pas donner un troisième sens à `sorte` ; **à confirmer par `tech-architecte`** |
| `equipe` | texte | Celle du joueur |
| `hauteur` | nombre, m | Hauteur du ballon au contact : au-dessus de `ballon.hauteur_pied`, au plus `ballon.hauteur_tete` |
| `duel` | texte | `oui`, `non` |
| `point_vise` | point `[x, y]` | Dégagement : le point de chute D avant l'erreur ; remise : la position du partenaire visé, ou le centre du but adverse. **Proposition de la relecture**, pour vérifier R110 et R111 dans le journal |

Mots à ne pas confondre : `tete` est déjà une valeur de `duel.declencheur` ; `degagement` est déjà un genre d'événement (le dégagement du pied, R46) : une tête d'issue `degagement` n'écrit **pas** de ligne `degagement` (R111). `hauteur` porte le même nom que dans `controle`, avec une autre plage.

### 6.5 La ligne `fin`

Fixée par le plan technique : le nombre de pas, de trames et d'événements, et l'empreinte du match.

## 7. Les listes fermées

| Liste | Valeurs | Où |
|---|---|---|
| État du ballon | `tenu`, `libre`, `mort` ; et `absent`, dans une situation de test sans ballon seulement (S01 ; forme acceptée par le CTO à la tâche 1.2, jamais dans un match) | R11 ; R4 |
| Phase d'une équipe | `relance`, `attaque_placee`, `bloc_defensif`, `phase_arretee` (la transition n'existe pas avant l'étape 4) | R18 |
| État de possession d'une photo | `avec_ballon`, `sans_ballon` | R21 |
| Rôles d'un emplacement | `relance`, `attaque_placee`, `defense` | R19 |
| Trajectoire | `sol`, `lobee` | R87 |
| Type de relance (consigne `relance.type`) | `courte`, `mixte`, `longue` | R39 |
| Sorte de remise (`remise_en_jeu.sorte` ; et `passe.remise`, qui ajoute `non`) | `coup_d_envoi`, `touche`, `six_metres`, `coup_franc` ; lot 15 : `corner`, `penalty` (aussi dans `centre.remise` et dans le champ `remise` d'un `tir`, écrit seulement pour un penalty ou un coup franc direct) | R65, R202, R203, R207 |
| Sorte de duel (`duel.sorte`) | `sol`, `aerien` | R81, R85 |
| Issues d'un tir | `cadre`, `non_cadre`, `contre`, `sans_suite` | R56 |
| Gestes, étape 1 | `PASSER`, `TIRER`, `CONDUIRE`, `TEMPORISER`, `DEGAGER`, `CENTRER`, `CONTROLER`, `ARRETER` | R87 |
| Gestes, étape 2 | `DRIBBLER`, `TACLER`, `DISPUTER_DE_LA_TETE` | R87 |
| Motifs, étape 1 | `placement`, `demarquage`, `reception`, `interception`, `ballon_libre`, `remise`, `gardien`, `conduite`, `temporisation` (les deux derniers ajoutés à la reprise, pour le porteur : demande 16) | R61, R87 |
| Motifs, étape 2 | `cadrage`, `coupe_ligne`, `pressing`, `alignement`, `marquage`, `couverture`, `elimine` | R87 |
| Motif, protéger l'axe (2026-12-13, à coder) | `fermeture_axe` : un fermeur de R100 déplacé vers la ligne de tir. R98 et R101 réutilisent `cadrage` et `couverture`. Aucun champ nouveau dans l'état ni la photo | R100 |
| Motifs, principes de l'étape 2 (2026-12-13, à coder) | `retour` : défenseur battu en duel qui revient côté but (R103). ~~ou membre de la ligne passé par le ballon qui court (R107)~~ (2026-12-15, tour 2 : R107 ne change que l'allure, jamais le motif). `anticipation` : défenseur parti vers son point de coupe avant la frappe (R104). R102, R106, R108 à R112 réutilisent `cadrage`, `couverture`, `interception`, `reception` | R103, R104, R107 |
| Motif, fermeture des lignes (2026-12-16, cycle 2.6 lot 1, à coder, éteint par défaut) | `ombre` : joueur hors de la ligne défensive posé sur la ligne de passe d'une menace (R116 à R118). Champ de journal associé (nom à choisir par la Technique) : numéro de l'adversaire dont il ferme la ligne, entier, **présent seulement pour le motif `ombre`** (sinon l'empreinte change lot éteint). Réglages `ombre.rayon` (8 m) et `ombre.distance_receveur` (2 m), au moins 0 | R116 |
| Motif, sortir ou tenir (2026-12-16, cycle 2.6 lot 2, à coder, éteint par défaut) | `resserrement` : un membre de la ligne, autre que le couvreur, ramené à `ligne.intervalle_max` de son voisin pendant la sortie d'un membre de la ligne (R125). Aucun champ de journal nouveau. R119 à R124 réutilisent `cadrage`, `pressing`, `couverture`, `marquage`. Réglages : `sortie.profondeur_ligne` (5 m, ≥ 0), `sortie.angle_max` (45°, 0 à 90), `sortie.angle_interieur` (20°, 0 à 90), `sortie.demi_largeur_axe` (9,16 m, ≥ 0), `approche.distance` (6 m, ≥ 0), `approche.allure_min` (0,3, entre 0 et 1), `ligne.intervalle_max` (10 m, > 0). Clés de situation (`regles_allumees`) : `sortie_couverte`, `angle_de_sortie`, `couvreur_au_point`, `partage_de_la_ligne`, `profondeur_de_sortie`, `approche_freinee`, `resserrement_de_la_ligne` | R119 à R125 |
| Motif, appels dans la surface (2026-12-22, lot « jeu ouvert », R179, codé, éteint par défaut) | `appel_surface` : un joueur de l'équipe qui a le ballon, hors porteur et hors ligne défensive, court vers un des trois points de la surface adverse (premier poteau, point de penalty, second poteau) quand le porteur est sur l'aile dans le dernier tiers. Allure 1. Aucun champ de journal nouveau, aucun réglage nouveau |
| Pressing sur la passe (2026-12-20, chantier 1, R126 à R130, **codé le 2026-12-20**, éteint par défaut) | Aucun motif nouveau (R126 et R127 réutilisent `cadrage` et `pressing`). Champ nouveau de la désignation d'une équipe, à côté de son option : **« déclenchement »** (`Declenchement` dans la spécification), texte ou vide : vide, `ferme`, `presse` ; écrit seulement pour une désignation faite par R126 et ses suites (même porteur, même désigné) ; dans l'état et la photo (la Décision n'a pas de mémoire), **jamais au journal** ; vide si R127 est éteinte. Pendant le vol, `NumeroDuPorteurVu` de la désignation est le receveur visé R. Réglages : `declenchement.demi_angle` (45°, 0 à 90), `declenchement.rayon_soutien` (10 m, > 0), `designation.marge_maintien` (1 m, ≥ 0) : deux domaines nouveaux. Clés de situation (`regles_allumees`) : `pression_sur_la_passe`, `declencheurs_de_pression`, `sortant_engage`, `marge_de_maintien`, `fuite_seule` | R126 à R130 ; `04-chantier-1-pressing-sur-la-passe.md` |
| Défense collective (2026-12-21, chantier 4, R149 à R157, codé le 2026-12-21, éteint par défaut) | Motif nouveau `engagement` : le défenseur désigné en zone de danger, couvert ou dernier, posé à `tacle.distance` du porteur (R152) ; écrit seulement R152 allumée. R149, R153, R154 réutilisent `marquage`, `couverture`, `resserrement` ; R157 réutilise `gardien`. Champ `bloquee_par` de `conduite` (R155). Réglages `ligne.ecart_recul` (8 m, ≥ 0), `corps.rayon` (0,5 m, > 0, proposé). Clés de situation : section 4.6 | R149 à R157 ; `07-chantier-4-defense-collective.md` |
| Corrections du diagnostic (2026-12-21, R158 à R163, **codé le 2026-12-21**, éteint par défaut) | Aucun motif nouveau. `tir.lecture` : `bon`, `mauvais`. Paramètre facultatif `lecture_du_gardien` du geste TIRER forcé par une situation : `bon`, `mauvais` (impose la lecture de R162 à la place du tirage, qui est fait quand même ; refusé avec un message pour toute autre valeur). Six clés de `regles_allumees` : `portee_du_gardien_estimee`, `frappe_qui_monte`, `fermeture_du_porteur_libre`, `sortie_gardee`, `gardien_qui_anticipe`, `gardien_ferme_l_angle` | R158 à R163 ; `08-lot-de-corrections-du-diagnostic.md` |
| Tir et gardien (2026-12-20, chantier 2, R131 à R139, **codé le 2026-12-21**, éteint par défaut) | Motifs nouveaux du gardien : `fermeture_gardien` (il ferme l'attaquant seul à `gardien.distance_fermeture` ou moins, cible le ballon, posture basse pour R135) et `sortie_gardien` (il sort sur un ballon libre qu'il atteint le premier dans sa surface). `tir.surface` : `interieur`, `cou_de_pied`. `tir.pied_du_tir` et paramètre `pied_du_tir` du geste TIRER : `fort`, `faible`. Attribut `pied` : `droit`, `gauche`. Paramètres `vitesse` (m/s) et `p_estime` du geste TIRER. Aucun champ nouveau dans l'état : tout se recalcule sur la photo (la photo porte déjà le motif) | R131 à R139 ; `05-chantier-2-tir-et-gardien.md` |
| Issue d'une `anticipation` (2026-12-13, à coder) | `juste`, `fausse`, `interrompue` | R105 |
| Cause d'une `anticipation` (2026-12-13, à coder) | `evidente`, `intuition` | R104 |
| Issue d'une `tete` (2026-12-13, à coder) | `degagement`, `remise` | R110 |
| `tir.repli`, `tete.duel` (2026-12-13, à coder) | `oui`, `non` | R113, R109 |
| Motif des situations de test | `impose` : cible et allure imposées, ou position imposée à chaque pas. Jamais dans un match. Un joueur « figé » ne porte aucun motif (ajouté à la retouche du 2026-12-10) | R87 |
| Flux de hasard | `decision`, `physique`, `arbitre` | R3 |
| Moteurs | `factice`, `agents`, `zones` | Plan technique |
| Positions fournies par un moteur | `continues`, `par_zone`, `aucune` | Plan technique |
| Cause dominante d'un `controle` (2026-12-13, tâche 2.2g, à coder) | `aucune`, `hauteur`, `vitesse`, `pression`, `surprise` | R59 |

## 8. Les mots employés dans plusieurs sens

C'est le contrôle propre à ce fichier : un même mot ne doit pas désigner deux choses dans un même endroit.

| Mot | Ses sens | Gênant ? |
|---|---|---|
| `type` | Champ qui distingue les lignes du journal (plan technique) ; clé `relance.type` de la tactique | **Réglé à la reprise** : le champ propre de `duel` et de `remise_en_jeu` s'appelle `sorte` (demande 15). Les deux sens restants vivent dans deux fichiers différents. La liste des tests lisait `type` dans `NSO-C8` et `NSO-C10` : à faire suivre par l'Équilibreur |
| `point_vise` | `[x, y]` sur le terrain, pour `passe`, `centre`, `degagement` | **Réglé à la reprise** : celui d'un tir s'appelle `vise_but` |
| « couvert » (2026-12-16, lot 2) | R102 : un partenaire côté but à 8 m au plus du défenseur (il presse ou il cadre). R119 : un partenaire de la ligne qui atteint à temps la projection du point de couverture (il sort ou il tient) | Oui si on les confond : deux fonctions distinctes dans le code, avec deux noms différents. Aucune ne remplace l'autre |
| y | Largeur dans le repère du terrain ; dans le repère du but, le même y, lu sur la ligne de but | Non : c'est le même axe, son signe est fixé (section 3) |
| `equipe` | Dans un événement : l'équipe du `joueur`. Dans un objet joueur (`touche_par`, `contre_par`) : l'équipe de ce joueur-là | Non : une seule règle (6.3) |
| `gardien` | Champ du joueur dans le fichier d'équipe (oui ou non) ; champ de l'en-tête du journal, par équipe (un numéro, demande 13) ; motif de déplacement ; cause d'une `possession` | **À surveiller** : même nom, deux types (oui ou non, entier) dans deux fichiers. À régler avec la Technique quand elle reprendra la demande 13 |
| `but` | Genre d'événement ; issue de `ballon_mort`. Et `vise_but` : le point visé dans le but | Non |
| `bloc.…`, `progression.…` | Consignes de la tactique (`bloc.hauteur`) et valeurs de réglage du moteur (`bloc.decalage_hauteur`) | Non : deux fichiers différents, aucun nom en double. À ne pas mélanger |
| `passe`, `tir`, `controle`, `dribble` | Attribut du joueur ; genre d'événement ou curseur de rôle ; domaine de valeurs de réglage | Non : le fichier où le mot apparaît dit lequel |
| `centre` | Curseur de rôle ; genre d'événement ; domaine de valeurs | Non, même raison |
| `conduite` | Curseur de rôle ; genre d'événement ; domaine de valeurs ; motif (depuis la reprise) | Non, même raison |
| `temporisation` | Domaine de valeurs ; motif (depuis la reprise) | Non |
| `remise` | Champ de `passe` ; cause d'une `possession` ; motif de déplacement ; domaine de valeurs | Non, même raison |
| `touche` | Sorte de remise ; issue de `ballon_mort`. Et `touche_par` : « touché par » | Non, mais `touche_par` se lit mal : à garder en tête |
| `relance` | Phase ; rôle ; groupe de consignes | Non : c'est voulu, les trois vont ensemble |
| `ballon_libre` | Cause d'une `possession` ; nature d'un `controle` ; motif | Non |
| `interception` | Cause d'une `possession` ; nature d'un `controle` ; motif | Non |
| `pied` (2026-12-20, chantier 2) | Attribut du joueur (`droit`, `gauche`). Le champ de la ligne `tir` et le paramètre du geste TIRER (`fort`, `faible`) s'appellent `pied_du_tir` | **Non depuis le 2026-12-21** : deux noms (tranché, codé ainsi). Texte d'avant : même nom, deux listes de valeurs, proposition de relecture `pied_du_tir`, à trancher par `design-tactique` avant le code |
| `vitesse` (2026-12-20) | Attribut (0 à 100) ; paramètre du geste TIRER et champ de `tir` (m/s) | Non : le fichier dit lequel ; l'unité les sépare |
| `surface` (2026-12-20) | Surface de frappe (`tir.surface`) ; « sa surface » de réparation (R137, R138) | Non : la surface de réparation n'est jamais un champ |
| `ligne.tolerance` | Tolérance de la ligne défensive (R22) et de la ligne du milieu (R90) | Non tant que les deux lignes doivent se régler ensemble ; à dédoubler sinon, au choix de l'Équilibreur |

## 9. Points ouverts du modèle

Les points P1 à P15 et T1 à T6 de la première relecture ont tous reçu une réponse ; leur état est dans le paragraphe « Après la reprise » de la note de relecture, en tête de la spécification. Ce qui reste ouvert **pour ce fichier** :

| Sujet | Ce qui manque au modèle | À qui |
|---|---|---|
| `phase` en fin de période | **Réglé** : R18 dit que le `ballon_mort` de fin de période n'écrit aucune ligne `phase` | — |
| Pas du coup d'envoi | Avec la numérotation de R1, les quatre lignes du coup d'envoi d'une période portent-elles le pas 0 ou le pas 1 ? Proposition : le pas 0 pour la première période | `design-tactique` |
| Temps d'accès de R57 | Sa formule suppose une accélération constante ; elle n'est plus exacte avec le profil de R8 (un dixième de seconde au plus) | `design-tactique` |
| `tir.pas_fin` | Quand la ligne `tir` est écrite si la trajectoire ne coupe jamais le plan de la ligne de but (R54) | `design-tactique` |
| Motif après R26 | R26 déplace une cible sans porter de motif ; R29 donne « le motif de la dernière correction qui a déplacé la cible » | `design-tactique` |
| `carte_de_valeur` | Réglé le 2026-12-11 : clés `max`, `portee`, `plancher` ; champ présent aussi dans l'en-tête d'un match. Reste : l'écrire dans le code | La Technique |
| Demandes 12 à 17 | Les champs `ligne_defensive`, `meneur_ligne`, `ligne_du_milieu`, `gardien`, `carte_de_valeur` de l'en-tête ; `sorte`, `vise_but`, `pour` ; les motifs `conduite` et `temporisation` ; `equipe` dans l'enveloppe : aucun n'est dans le plan 0.3 | La Technique |
| Demandes 2 et 3 | Ordre des lignes à issue différée : **réglé**, contrat en 6.3 (reste à le reporter au plan technique, `tech-architecte`) ; contenu de la `trame` ; façon d'y désigner un joueur | La Technique |
| Champs de l'étape 2 (5.1) | Leurs noms dans le code et dans la photo ; ce que l'état porte comme vitesse pour un joueur « déplacé par la situation » (point 5 de la consigne de la tâche 2.1) | La Technique, tâche 2.1 |
| Propositions 36 à 39 | Les champs de 5.1 supposent ces propositions acceptées (défenseur rechoisi toutes les demi-secondes ; délai d'une seconde après un duel ; duel de la tête après un rebond). Si Raphaël en refuse une, relire 5.1 | Raphaël |
| Situations de test | Noms des champs d'un fichier de situation (demande 4) | La Technique |
| Scénario | Forme d'un fichier de scénario | La Technique |
| Points à valider | `[AV 20]` ligne du milieu ; `[AV 21]` freinage : tranché le 2026-12-10 (arrêt net sur la cible) ; `[AV 24]` profil de la course et ses trois valeurs : si Raphaël le refuse, les trois valeurs passent à 0 ; 1 ; 0 et les nombres de S01, S10, S32 se recalculent ; `[AV 22]` le gardien provisoire lit `relance.type` ; `[AV 23]` convention de repère. Si Raphaël refuse le 20 : `ligne_du_milieu` sort de l'en-tête. Si le 23 change : toute la section 3 | Raphaël |
| Liste des tests | Elle lisait `type` (`NSO-C8`, `NSO-C10`) et trois issues de `tir` : à aligner sur `sorte` et `sans_suite` | L'Équilibreur |

## 10. Comment vérifier ce fichier

Rien n'est lançable. Quatre contrôles à la lecture, faisables par Raphaël.

1. Ouvrir la spécification, tableau « Entrée : un joueur » : on doit y retrouver les dix-sept champs de la section 4.1, avec les mêmes noms et les mêmes plages.
2. Ouvrir la spécification, tableau « Sortie : les événements du journal » : dix-sept lignes ; chaque `genre` et chaque champ entre accents graves doit se retrouver tel quel dans la section 6.4. En particulier : `sorte` dans `duel` et `remise_en_jeu`, `vise_but` et quatre issues dans `tir`, `pour` dans `but`, `equipe` dans chacun des dix-sept.
3. Dans la spécification, tableau « Les valeurs de réglage du moteur » : compter les lignes dont le nom commence par `tir.` ; on doit en trouver 22, comme dans la section 4.6. Même contrôle avec `duel_aerien.` (8), `remise.` (3), `gardien_provisoire.` (9), `passe.` (19) et `defense.` (14). Le tableau entier compte 186 lignes, dont sept commencent par `deplacement.`.
5. Depuis la retouche du 2026-12-10, une chose est lançable : `python3 specs/moteur-de-match/calculs/course.py`, depuis la racine du dépôt. On doit lire à la dernière ligne « RÉSULTAT : aucun écart ». Ce programme n'avait pas encore été lancé quand cette ligne a été écrite.
4. Chercher dans ce fichier le mot `type` entre accents graves : il ne doit plus apparaître dans aucun tableau de la section 6.4.

## 11. Tenue

| Date | Ce qui a changé | Spécification relue |
|---|---|---|
| 2026-12-10 | Création | `specs/moteur-de-match/01-etapes-1-2.md` |
| 2026-12-10 | Mise à jour après la reprise de `design-tactique`. `sorte` remplace `type` (`duel`, `remise_en_jeu`) ; `vise_but` remplace `point_vise` dans `tir` ; issue `sans_suite` du `tir` ; `franchit` peut être vide ; `but` gagne `pour` ; `equipe` écrit dans les dix-sept événements, avec sa règle ; objets `sens`, `touche_par`, `contre_par` ; convention de repère et d'angles (section 3) ; ligne du milieu (R90) ; freinage de R8 (aucun champ) ; motifs `conduite` et `temporisation` ; forme de `reglages_tactiques_non_lus` ; cinq champs demandés dans l'en-tête (demandes 12 à 14) ; valeurs de 179 à 183 ; situations de 39 à 42, avec leur vocabulaire ; sections 8 et 9 refaites | La même, après reprise |
| 2026-12-10 | Retouche ciblée « course du joueur et règles du placement ». Numérotation des pas (section 1) ; rôle des cinq curseurs non lus et leurs quinze lignes (4.3) ; valeurs de 183 à 186, domaine `deplacement` de 4 à 7 (4.6) ; R8 récrite, « sans freinage » à dire dans le déplacement (section 5) ; état de ballon `absent` et motif `impose` (section 7) ; points ouverts mis à jour, `[AV 21]` tranché, `[AV 24]` ajouté (section 9) ; un cinquième contrôle, lançable (section 10) | La même : R1, R4, R7, R8, R18, R87, R88, S01, S03, S10, S32, S34 |
| 2026-12-11 | Report des ajouts de la relecture de la tâche 2.0a (retouche après la relecture du CTO). Vocabulaire des gestes forcés de l'étape 2, tirages imposés d'un duel, fin du statut « déplacé par la situation », quatre situations à geste forcé (4.7) ; champs de l'état pour la défense et les duels, paramètre `agressivite` de `TACLER` (5.1, nouvelle) ; « sans freinage » réservé au ballon au sol (5) ; contrat de l'ordre des lignes du journal (6.3) ; points ouverts (9) | La même : R57, R75, R76, R80, R82 à R85, S29 à S38, situations forcées |
| 2026-12-11 | Reprises après les tâches 2.1, 2.1b et 2.1c (relecture du CTO). Gardien provisoire : vitesse et accélération de réglage partout, réaction de R57 par `gardien_provisoire.niveau`, pas encore codée (4.1) ; `sans_erreur` refusé sur un duel forcé, S39 n'est pas un fichier (4.7) ; « éliminé jusqu'au pas » confirmé borne comprise, « choix de course au ballon en l'air » proposé, en attente de Raphaël (5, 5.1) ; `porteur` et `defenseur` à `null` dans un duel aérien (6.4). Aucun réglage ajouté | La même : R51, R57, R68, R84, R85, R95, S27, S35, S39 |
| 2026-12-12 | Variante 2.1e de R57, puis sa retouche après l'étape 2 (relecture du CTO). « Choix de course au ballon » étendu au ballon au sol, « pas où le ballon atteint son point d'accès » et « début du segment du ballon » (5.1) ; `chasse.marge_attente` comptée : 192 valeurs, domaine `chasse` à 2 (4.6) | La même : R57 (variante 2.1e et retouche) |
| 2026-12-12 | Blocage de la graine 18 (proposition, point 41). « Pas où il a obtenu le ballon » (5.1) ; deux valeurs `temporisation.*` proposées, non comptées (4.6) ; situation S43 | La même : R31, R45, R76, S40, S43 |
| 2026-12-12 | Joueurs au ballon et passes coupées dès la frappe (R57, R58). `chasse.k_interception` et `controle.rayon_surpris` (4.6). Aucun champ d'état : le filtre « avant le receveur » lit le point gardé du visé ; « surpris » se déduit de la réaction en cours (section 5). Mot à ne pas confondre : « abscisse sur la trajectoire » (distance parcourue par le ballon) et u du repère d'équipe | La même : R57, R58, R45 (graine 18) |
| 2026-12-13 | Temps de réaction (tâche 2.2e). `anticipation.reaction_max` remplacée par `anticipation.reaction_moyenne` et `anticipation.reaction_ecart` : 197 valeurs (4.6). Aucun champ d'état : la réaction en cours (section 5) se compte toujours depuis le pas de la frappe ou du début de la trajectoire | La même : R57, R58, R75 |
| 2026-12-13 | Le passeur lit la ligne au temps (tâche 2.2f). `passe.marge_ligne` : 198 valeurs, domaine `passe` à 20 (4.6). Aucun champ d'état : la fermeture f se calcule à chaque décision depuis l'état du pas. Mots : « retard » d'un adversaire (secondes, temps d'accès moins temps du ballon) ; « arrivée » (D, ou le point d'arrêt si le ballon s'arrête avant) | La même : R37, R38, R72, S12, S13 |
| 2026-12-13 | Principes de l'étape 2 (R97 à R113, relectures des tours 1 et 2 ; rien n'est codé). Seize valeurs proposées, non comptées (4.6) ; marques « en retour », « en anticipation », « désigné dépassé à sa désignation », « ballon disputé », point de tête gardé, et ce qu'une situation doit pouvoir dire en plus (5.2, nouvelle) ; champ `repli` de `tir`, événements `anticipation` (issue `interrompue` comprise) et `tete` (6.4) ; motifs `retour` et `anticipation`, quatre listes fermées (7). Deux points laissés à `tech-architecte` : `issue` ou `sorte` pour la tête, forme de l'interrupteur d'une règle | La même : R102 à R113, S53 à S59, S35 |
| 2026-12-13 | Le contrôle raté devient un geste (tâche 2.2g). Sept valeurs `controle.*` retirées, huit ajoutées : 199 valeurs, domaine `controle` à 15 (4.6). Sept champs ajoutés à l'événement `controle` (6.4) ; liste fermée des causes (7). Aucun champ d'état : la vitesse et la hauteur au contact, la pression et la réaction en cours sont déjà connues ; le ballon raté garde une vitesse, que l'état porte déjà (section 5). Mots : « réception ratée » (définition commune, sous R59) ; « manque » de préparation (part de la réaction non écoulée, 0 à 1) ; `aucune` est aussi une valeur de « positions fournies par un moteur » : pas de confusion, le champ dit lequel | La même : R58, R59, R60, S03, S22, S23, S44 à S48 |
| 2026-12-14 | Anticiper une passe, correction du point de coupe (R104, R105). Événement `anticipation` (6.4) : `pas_fin` défini issue par issue ; `interrompue` couvre la fin de période. Aucun champ nouveau, aucune valeur nouvelle. Mots : « rencontre » (contact prévu du receveur, estimé par la formule de R57, départ arrêté, sans réaction) ; « retard à la coupe » (retard d'un défenseur sur les seuls points en amont de la rencontre), à ne pas confondre avec le « retard » de 2.2f, qui va jusqu'au point visé et fait les notes du porteur. La marque « en anticipation » (5.2) ne change pas de forme : son point C est désormais toujours en amont de la rencontre | La même : R104, R105, S55, S56 |
| 2026-12-15 | Le passeur lit la ligne jusqu'à la rencontre du receveur (correction de 2.2f) et S56 reposée (points 98 et 99 ; rien n'est codé). Clé facultative `tirages_de_lecture` d'une situation, proposée (4.7, 5.2). Aucune valeur de réglage, aucun champ d'état : W_X et la pression au receveur se recalculent à chaque décision. Mots : « rencontre » W, désormais lue aussi par 2.2f ; le « retard » de 2.2f et le « retard à la coupe » de R104 deviennent le même nombre (la mise en garde du 14 tombe quand 2.2f est codée) ; « terme de réception » pr_X (point 98) : la pression de R35 lue au receveur, chaque adversaire mesuré par la plus petite de ses distances à W_X et au receveur ; « dans ses jambes » se lit sur [ballon, W_X] | La même : R37, R104, S55, S56, S43 |
| 2026-12-15 | Correction du tour 2 de 2.2f (sous R38 ; rien n'est codé). Aucune valeur de réglage : le centième de seconde est un pas de calcul, gardé hors du fichier de réglages. Aucun champ d'état. Mot : « points lus » (positions du ballon prévues tous les centièmes de seconde, par le mouvement de R12 dans le pas ; le dixième de chaque pas est Q_k) : le retard de 2.2f et le retard à la coupe se lisent sur eux, la rencontre W et le point de coupe C restent des Q_k | La même : R37, R104, S12, S55, S56 |
| 2026-12-20 | Chantier 2, le tir et le gardien (R131 à R139 ; rien n'est codé). Trois attributs : `pied`, `pied_faible`, `reflexes` (4.1, vingt champs) ; 27 valeurs proposées, domaine nouveau `gardien`, une valeur en liste (4.6) ; quatre champs de `tir` écrits seulement interrupteur allumé : `vitesse`, `surface`, `pied`, `p_estime` (6.4) ; motifs `fermeture_gardien`, `sortie_gardien` et listes fermées (7) ; `pied`, `vitesse`, `surface` à double sens (8). Aucun champ d'état. Programme : `calculs/tir_et_gardien.py` | `05-chantier-2-tir-et-gardien.md` : R131 à R139, S81 à S87 |
| 2026-12-20 | Ajout de la section 12, « Mesures du lot différencié » (chantier 0 de l'audit du 2026-12-20, outil `./simu lot --differencie`). Aucun champ du journal, aucune valeur de réglage, aucune règle ne change | Aucune : un outil de mesure, il lit le journal et les notes du porteur déjà produits |
| 2026-12-20 | Chantier 1, le pressing sur la passe (R126 à R130), **codé**, éteint par défaut. Trois valeurs comptées : 228 valeurs, domaines nouveaux `declenchement` et `designation` (4.6). Champ « déclenchement » de la désignation, dans l'état et la photo, jamais au journal (5.1). Cinq clés de `regles_allumees` (7). Huit compteurs `pressing_passe.*` du lot différencié (12). Aucun champ du journal, aucun motif nouveau | R126 à R130 ; S79, S80 et leurs variantes ; `s76-sans-regle-engage`, `s76-il-avance-engage`, `s78-conduite-engage` |
| 2026-12-21 | Chantier 2, le tir et le gardien (R131 à R139), **codé**, éteint par défaut. Trois attributs facultatifs `pied`, `pied_faible`, `reflexes` et champ d'en-tête `attributs_par_defaut` (4.1). 29 valeurs comptées : 257 valeurs, domaine nouveau `gardien` ; `tir.parts_de_vitesse` écrite en trois valeurs (4.6). Champs de `tir` : `vitesse`, `surface`, `pied_du_tir`, `p_estime` (6.4). Motifs `fermeture_gardien`, `sortie_gardien` ; neuf clés de `regles_allumees` (7). `pied` n'a plus deux sens (8). Compteurs `tir_gardien.*` du lot différencié (12). Aucun champ d'état | R131 à R139 ; S81 à S87 et leurs variantes (24 fichiers) ; `calculs/tir_et_gardien.py` |
| 2026-12-21 | Chantier 3, la valeur du jeu (R140 à R148), **codé le 2026-12-21**, éteint par défaut (option `--avec-valeur-du-jeu`, toujours avec `--avec-tir-et-gardien`). Trois valeurs comptées (260 en tout), domaines nouveaux `menace` et `course` ; douze valeurs « note » mises à l'échelle e ; unité « probabilité » ; neuf clés de `regles_allumees` ; option `conduite_aile` (4.6). Champs de plus des notes du porteur et compteurs `valeur_du_jeu.*` (12). Aucun champ du journal ni d'état | `06-chantier-3-valeur-du-jeu.md` : R140 à R148, S88 à S94 ; `calculs/valeur_du_jeu.py` |
| 2026-12-21 | Chantier 4, la défense collective (R149 à R157), **codé le 2026-12-21**, éteint par défaut (option `--avec-defense-collective`, toujours avec `--avec-pressing-sur-la-passe` ; elle allume aussi R116 à R125). Deux valeurs comptées (262 en tout), domaine nouveau `corps` ; neuf clés de `regles_allumees` ; motif `engagement` ; champ `bloquee_par` de `conduite`. *Tel que codé* : les notes du porteur portent en plus, R156 allumée, `couvreur` (numéro du couvreur projeté par Π, ou rien) et `recul_ligne` (m, le plus grand recul d'un membre de la ligne dans Π, ou rien) ; compteurs hors journal `defense_collective.*` (bloc « Défense collective » des commandes `match` et `lot --differencie`). 30 situations (S95 à S102 et `s84-entre-poteaux`), 283 en tout | `07-chantier-4-defense-collective.md` : R149 à R157, S95 à S102 ; `calculs/defense_collective.py` |
| 2026-12-21 | Lot de corrections du diagnostic (R158 à R163 et D1), **codé le 2026-12-21**, éteint par défaut (option `--avec-corrections-du-diagnostic`, toujours avec les quatre options des chantiers 1 à 4 ; **depuis la mesure du même jour, elle n'allume plus R161**, voir la ligne suivante). Six valeurs comptées (268 en tout), aucun domaine nouveau ; six clés de `regles_allumees` ; champ `lecture` de `tir` ; paramètre `lecture_du_gardien` du geste TIRER ; un tirage de plus par tir sur le flux `physique` (R162) ; D1 : `reflexes` écrit pour les gardiens de `equipe-forte` (40) et `equipe-faible` (80), et `attributs_par_defaut` ne cite `reflexes` que s'il manque à un gardien ; compteurs hors journal `corrections.*` (bloc « Corrections du diagnostic » des commandes `match` et `lot --differencie`). 34 situations (S103 à S109 et leurs variantes), 317 en tout | `08-lot-de-corrections-du-diagnostic.md` : R158 à R163, D1, S103 à S109 ; `calculs/ecrire_situations_s103_s109.py` (le programme `calculs/corrections_du_diagnostic.py` annoncé n'existe pas) |
| 2026-12-21 | **R161 (sortie gardée) sortie du groupe du lot de corrections.** R161 est sortie du groupe le 2026-12-21 : codée à la lettre, elle ne tient pas son critère (les allers-retours de désignation montent de 72,4 à 1043,5 par match sur le lot différencié de 20 graines) ; cause : 1086,1 remplacements par match d'un désigné dépassé par un autre dépassé ; règle à récrire, code gardé. `--avec-corrections-du-diagnostic` allume R158, R159, R160, R162 et R163 ; option nouvelle `--avec-sortie-gardee` (R161 en plus ; refusée sans `--avec-corrections-du-diagnostic`, le message dit pourquoi et donne la commande entière ; `match`, `rejouer`, `lot --differencie`). Aucune valeur, aucune clé, aucun champ de journal ne change : la clé `sortie_gardee` de `regles_allumees` et `designation.marge_relais` restent. Dossier du lot avec R161 : suffixe `-sortie-gardee` après `-corrections-du-diagnostic`. Empreintes éteint inchangées ; avec les corrections (sans R161) : graine 42 `fa94.50ba.c2cc`, graine 18 `ee05.beba.be6b` ; avec `--avec-sortie-gardee` en plus : celles d'avant (`cc10.4fb1.f799`, `ded6.0d44.5b97`) | `08-lot-de-corrections-du-diagnostic.md` (« État au 2026-12-21 ») ; `jeu/LISEZMOI.md` |
| 2026-12-21 | Lot « valeur de la possession » (R164 à R169), **codé le 2026-12-21**, éteint par défaut (option `--avec-valeur-de-la-possession`, toujours avec les quatre options des chantiers 1 à 4 et `--avec-corrections-du-diagnostic` ; `match`, `rejouer`, `lot --differencie`). Deux valeurs comptées (270 en tout), domaine nouveau `possession` ; six clés de `regles_allumees` ; champs de plus des notes du porteur (`v0`, `suite`, `suite_de`, `presseur_du_duel`, `contact`, `pdef`, `perte`) et compteurs `possession.*`. Aucun champ du journal ni d'état. **Mesuré le même jour : le duel prévu (R166, R167) se trompe de plus du simple au double (perte prévue 0,1 %, constatée 6,5 %) ; à reprendre avant tout allumage** | `09-lot-valeur-de-la-possession.md` : R164 à R169, S110 à S116 ; `jeu/LISEZMOI.md`, « La valeur de la possession » |
| 2026-12-21 | Chantier 5, « contacts et duels » (R170 à R173), **codé le 2026-12-21**, éteint par défaut (option `--avec-contacts-et-duels`, toujours avec les quatre options des chantiers 1 à 4 ; `match`, `rejouer`, `lot --differencie`). **Aucune valeur nouvelle** (270 en tout ; les `mecanisme` de `ballon.hauteur_tete`, `faute.base` et `faute.part_dos` sont récrits, l'empreinte des réglages ne change pas). Quatre clés de `regles_allumees` : `tete_a_sa_portee`, `premier_contact_dispute`, `faute_sur_dribble`, `faute_aerienne`. Deux clés facultatives d'une situation (`frappe_en_cours`, `tirages_du_premier_duel_aerien`) et deux tirages pour un `DRIBBLER` forcé avec R172 (4.7). Aucun champ nouveau du journal : l'issue `faute` d'un duel au sol né d'un dribble, et la faute après un duel aérien (6.4). Compteurs `contacts.*` (12). **Mesuré le même jour : entre deux joueurs de portées inégales, R170 fait jouer le plus grand seul, avant que le ballon descende à la portée de l'autre : les duels aériens du lot différencié tombent de 19,1 à 3,4 par match (22,3 sans R170) ; à trancher avant tout allumage** | `10-chantier-5-contacts-et-duels.md` : R170 à R173, S118 à S121 ; `jeu/LISEZMOI.md`, « Les contacts et les duels » |
| 2026-12-22 | Lot « jeu ouvert » (R174 à R185), **dix règles codées le 2026-12-22** (R174 à R177, R179 à R184), éteintes par défaut (option `--avec-jeu-ouvert`, toujours avec les options des chantiers 1 à 5, `--avec-corrections-du-diagnostic` et `--avec-valeur-de-la-possession` ; `match`, `rejouer`, `lot --differencie`). **Aucune valeur nouvelle** (270 en tout), aucun tirage nouveau. Douze clés de `regles_allumees` : `reception_disputee` (R174), `espace_qui_vaut` (R175), `suite_du_choc` (R176), `centre_vers_un_partenaire` (R177), `tete_au_but` (R178), `appels_dans_la_surface` (R179), `retard_qui_ralentit` (R180), `suivant_qui_sort` (R181), `tacle_sur_la_situation` (R182), `faute_du_retard` (R183), `dernier_qui_engage` (R184), `premiere_touche` (R185). **`tete_au_but` et `premiere_touche` sont réservées : les écrire est refusé en clair** (R178 et R185 attendent les réponses de la Recherche ; leurs réglages `tete_but.vitesse`, `tete_but.facteur_dispersion`, `tir.part_premiere_touche`, `tir.duree_reglage` n'existent pas encore). Motif nouveau d'une trame : `appel_surface` (R179). Notes du porteur (hors journal), champs nouveaux d'une option : `garde_au_controle` et `garde_a_la_decision` (g0 et g1 de R174, écrits quand la réception est disputée), `centre_vers`, `p_vol`, `p_contact` (R177) ; composante nouvelle : `course_aile` (R175). Dossier d'un lot différencié : suffixe `-jeu-ouvert`. Compteurs `jeu_ouvert.*`. Aucun champ nouveau du journal | `11-lot-jeu-ouvert.md` : R174 à R185, S122 à S131 ; `jeu/LISEZMOI.md`, « Le jeu ouvert » |
| 2026-12-22 | Lot 13 « le gardien au moment du tir » (R193 à R197), **codé le 2026-12-22**, éteint par défaut (option `--avec-lot-13`, toujours avec les options des chantiers 1 à 5, `--avec-corrections-du-diagnostic`, `--avec-valeur-de-la-possession`, `--avec-jeu-ouvert` et `--avec-lot-12` ; pas `--avec-sortie-gardee` ; `match`, `rejouer`, `lot --differencie`). **Aucune valeur nouvelle** (les réglages réemployés sont dits dans le tableau de `01-etapes-1-2.md`), aucun attribut nouveau, aucun tirage ajouté ni retiré. **Cinq clés de `regles_allumees`** : `gardien_suit_la_passe` (R193 ; sans effet sans `gardien_bissectrice` et `gardien_entre_ses_poteaux`), `gardien_garde_la_passe` (R194 ; sans effet sans `gardien_ferme_l_angle`), `gardien_pose` (R195 ; sans effet sans `gardien_suit_la_passe`), `contre_pied_du_gardien` (R196 ; sans effet sans `arret_du_gardien` et `gardien_qui_reagit`), `pause_efface_les_duels` (R197). Aucun motif nouveau, aucun champ nouveau du journal ni de l'en-tête. Dossier d'un lot différencié : suffixe `-lot-13`. Compteurs hors journal `lot_13.*` (bloc « Lot 13 » de `match` et du lot différencié, règles allumées ; lot éteint, ils se lisent avec le programme `calculs/mesure_valeur_de_la_possession`). Le nombre d'avancées essayées par R194 (neuf) est une constante du code, pas un réglage | `13-lot-gardien-au-tir.md` : R193 à R197, S140 à S146 ; `jeu/LISEZMOI.md`, « Le lot 13 » |
| 2026-12-22 | Lot 14 « fermer le tireur » (R198 à R201), **codé le 2026-12-22**, éteint par défaut (option `--avec-lot-14`, toujours avec les options des chantiers 1 à 5, `--avec-corrections-du-diagnostic`, `--avec-valeur-de-la-possession`, `--avec-jeu-ouvert`, `--avec-lot-12` et `--avec-lot-13` ; pas `--avec-sortie-gardee` ; `match`, `rejouer`, `lot --differencie`). **Aucune valeur nouvelle** (les réglages réemployés, `axe.distance_danger`, `ligne.ecart_recul`, `pression.rayon` et `placement.allure_base`, sont dits dans le tableau de `01-etapes-1-2.md`), aucun attribut nouveau, aucun réglage tactique nouveau, aucun tirage ajouté ni retiré. **Quatre clés de `regles_allumees`** : `defense_lit_l_arrivee` (R198 ; sans effet si `axe.distance_danger` vaut 0), `fermeture_des_la_frappe` (R199 ; sans effet sans `pression_sur_la_passe`), `pression_de_face` (R200 ; règle le modèle du tir, commun à la Décision et à la Physique), `retour_defensif` (R201 ; sans effet sans R107, la compensation). Aucun motif nouveau, aucun champ nouveau du journal ni de l'en-tête (le désigné de R199 porte le motif `cadrage`). Dossier d'un lot différencié : suffixe `-lot-14`. Compteurs hors journal `lot_14.*` (bloc « Lot 14 » de `match` et du lot différencié, règles allumées ; lot éteint, ils se lisent avec le programme `calculs/mesure_valeur_de_la_possession`). Deux fichiers de tactique de test : `base-442-rigueur-8-a-1` et `base-442-rigueur-8-a-5` (curseur `rigueur_replacement` de l'emplacement 8, rôle défense) | `14-lot-fermer-le-tireur.md` : R198 à R201, S147 à S152 ; `jeu/LISEZMOI.md`, « Le lot 14 » |
| 2026-12-23 | Lot 14b « étalonnage de la précision » (décision de Raphaël du 2026-12-23), **codé le 2026-12-23**, éteint par défaut (option `--avec-lot-14b`, toujours avec les onze options d'avant, `--avec-lot-14` comprise ; pas `--avec-sortie-gardee` ; `match`, `rejouer`, `lot --differencie`). **Une valeur comptée (272 en tout), aucun domaine nouveau** : `tir.coefficient_dispersion_match` (4), marquée « ÉTALONNÉ sur la part de tirs cadrés réelle, pas sur les buts, valeur sans source publiée ». Elle multiplie les deux écarts-types de la dispersion du tir (R131) ; la loi mesurée ne change pas. **Aucune clé de `regles_allumees`** (une situation ne l'allume pas), aucun attribut, aucun tirage ajouté ni retiré, aucun champ nouveau du journal ni de l'en-tête. Dossier d'un lot différencié : suffixe `-lot-14b`. Programme de mesure : règle `l14b`, argument `coef=`, ligne `ETALONNAGE;` | Pas de fichier de spécification : consigne du CTO du 2026-12-23 ; `jeu/LISEZMOI.md`, « Le lot 14b » ; `moteur-de-match/calculs/etalonnage_de_la_precision/` |
| 2026-12-23 | Lot 15 « coups de pied arrêtés et cartons » (R202 à R211 ; `specs/moteur-de-match/15-lot-coups-de-pied-arretes-et-cartons.md`), **codé le 2026-12-23**, éteint par défaut (option `--avec-lot-15`, toujours avec les douze options d'avant, `--avec-lot-14b` comprise ; `match`, `rejouer`, `lot --differencie`). **Huit valeurs comptées (280 en tout), quatre domaines nouveaux** (`penalty`, `arret`, `tete_but`, `mur` ; `remise` existait) : `penalty.part_gauche` (0,42), `penalty.part_centre` (0,25), `remise.marge_surface` (0,5 m), `remise.attente_max` (300 pas), `arret.part_vitesse` (0,4), `tete_but.vitesse` (15 m/s, provisoire), `tete_but.facteur_dispersion` (1), `mur.ecartement` (0,5 m) ; lues même règles éteintes. **Neuf clés de `regles_allumees`** : `penalty` (R202), `corner` (R203), `arret_repousse` (R204), `placement_sur_corner` (R205), `coup_franc_direct` (R207), `mur` (R208), `coup_franc_dans_la_surface` (R209), `cartons` (R210), `exclusion` (R211) ; R206 est R178, clé `tete_au_but` du lot « jeu ouvert », qui n'est plus refusée (R185 l'est toujours). **Journal** : deux sortes de remise, `corner` et `penalty` ; une ligne nouvelle, `carton` (équipe et joueur du fautif, position de la faute, issue `jaune`, `deuxieme_jaune` ou `rouge`, champ `motif` : `occasion_nette`, `par_derriere` ou `attaque_prometteuse`), écrite juste après la ligne `faute` ; une issue nouvelle de la ligne `arret`, `repousse` (à côté de `capte`) ; deux champs facultatifs de la ligne `tir` : `remise` (`penalty` ou `coup_franc`) et `partie` (`tete`, pour une tête au but : aucune ligne `tete` n'est alors écrite). Rien de tout cela n'est écrit règles éteintes. Après une exclusion (R211), les trames portent un joueur de moins pour son équipe (les joueurs y sont nommés par leur numéro). **État du match, hors journal** : le plan de remise (les places que la Décision donne aux joueurs pour un corner, un penalty, un mur ou un coup franc envoyé dans la surface ; écrit par la boucle comme la désignation, effacé au premier contact), les cartons reçus, les exclus. **Situations** : sortes de remise `corner` et `penalty` au départ ; clé facultative `avertis_au_depart` (liste de `{ "equipe", "numero" }` : joueurs qui ont déjà un carton jaune, ajoutée pour S160 « deuxième jaune »). 39 situations (S153 à S161 et variantes), 538 en tout. Aucun attribut nouveau. Tirages : un tirage du flux `decision` (colonne du penalty) et un du flux `physique` (côté du gardien) par penalty, un second tirage `physique` par tête au but ; les cartons n'en consomment aucun. Détail dans `jeu/LISEZMOI.md`, « Le lot 15 ». |

## 12. Mesures du lot différencié

Le lot différencié (`./simu lot --matchs N --differencie`) lit le journal d'un match et les « notes du porteur » (l'observateur de décisions, hors journal : l'empreinte ne change pas), et en tire les mesures ci-dessous. **Une mesure ne vise aucun chiffre : elle compte un comportement.** Les conventions de rangement (3 m, 25 m, 30 m, 0,7 s, quarts de terrain) sont des conventions de lecture de l'audit, pas des réglages du jeu.

**Une possession** : de chaque événement `possession` (obtention du ballon par une équipe) au premier de : l'événement `possession` suivant, un `ballon_mort`, un `fin_de_periode`. Elle porte : l'équipe ; la durée en pas ; le nombre de passes de l'équipe dans l'intervalle (toute issue) ; la pression moyenne des décisions « jeu » de l'équipe dans l'intervalle (rien s'il n'y en a pas) ; la zone atteinte (le quart de terrain le plus avancé où le ballon est passé, de 1 = son quart à 4 = le dernier, dans le sens d'attaque de la période) ; l'issue, rangée dans l'ordre : `but` (un événement `but` de l'équipe), `tir` (au moins un tir), `sortie` (ballon mort), `fin_de_periode`, puis selon l'issue de la possession suivante : `passe_coupee` (`interception`), `tacle`, `ballon_libre`, sinon `autre` ; `fin_de_match` s'il n'y en a pas.

**Première touche** (décisions de cas `jeu` seulement) : part des décisions prises à 7 pas ou moins de l'obtention (champ `possession_pas` des notes du porteur) ; part des décisions « tir » prises dans ces 7 pas. **Pression à la réception** : la première décision de chaque obtention (le joueur change, ou son compteur de possession repart plus bas) donne la pression (R35, nulle ou non) et la distance de l'adversaire le plus proche ; on rapporte la part à zéro, la médiane et les quartiles de la distance, la part à moins de 2 m.

**Un tir** : équipe, distance au but adverse (m), angle d'ouverture (degrés, sous lequel le tireur voit les deux poteaux, but de 7,32 m), cadré ou non, but ou non (le dernier tir de l'équipe qui précède l'événement `but`), et l'estimation `p` du porteur (la réussite estimée de l'option `tir`, retrouvée dans la décision de même équipe, numéro et pas ; rien si le tir n'a pas de décision notée). Le rapport donne, par bande de distance et par bande d'angle, la conversion en buts avec son intervalle de Wilson, la part de cadrés, le `p` moyen, et l'écart conversion moins `p` en points. Le doc du moteur ne dit pas si `p` estime le but ou le cadrage : les deux colonnes sont données.

**Une passe** : longueur, gain vers le but adverse (négatif : vers l'arrière), déplacement latéral, sur le point visé (`point_vise`, sinon `arrivee`). Vers l'avant : gain de plus de 3 m ; vers l'arrière : moins de -3 m ; latérale sinon. Changement d'aile : déplacement latéral de 25 m ou plus. Passe longue : 30 m ou plus.

**Compteurs nommés** (`Comptes` d'un match) : `buts.A`, `tirs.A`, `passes.A`, `pas_de_possession.A` (et `.B`) ; `passes_avant`, `passes_laterales`, `passes_arriere`, `changements_d_aile`, `passes_longues`, `passe_issue.<issue>` ; `fautes`, `faute.<issue>`, `fautes_par.<équipe>` ; `duels_sol`, `duel_sol.<déclencheur>.<issue>`, `duels_aeriens`, `duels_aeriens_gagnes.<équipe>`, `tetes`, `tetes_sans_duel` ; `designation.pas_en_cadrage`, `designation.cadreurs_depasses`, `designation.allers_retours`, `designation.changements` (compteurs que le moteur tient hors journal) ; depuis le 2026-12-20 (chantier 1), huit compteurs de la Décision, hors journal aussi : `pressing_passe.passes_au_sol`, `pressing_passe.passes_avec_un_designe`, `pressing_passe.premieres_decisions`, `pressing_passe.premieres_decisions_proches` (adversaire le plus proche à 2 m ou moins), `pressing_passe.premieres_decisions_sans_pression`, `pressing_passe.changements_en_vol`, `pressing_passe.changements_en_vol_faute_de_temps`, `pressing_passe.changements_faute_de_couverture` ; depuis le 2026-12-21 (chantier 2), des compteurs de la Physique, hors journal aussi : `tir_gardien.tirs`, `tir_gardien.cadres_<bas, mi, haut>` et `tir_gardien.arrets_<bas, mi, haut>` (hauteur au plan du but : moins de 0,8 m, entre les deux, plus de 1,6 m), `tir_gardien.tirs_du_pied_faible`, `tir_gardien.part_<part>.<surface>.<cadre, non_cadre, contre>` (surface `sans_surface` quand R131 est éteinte), `tir_gardien.visee_h<0 à 2>_k<0 à 8>` (point visé, hauteur et largeur), `tir_gardien.visees_hors_carte`, `tir_gardien.avancee_tranche_<0 à 5>` (distance du gardien à sa ligne au pas du tir : moins de 1 m ; 1 à 2,5 ; 2,5 à 4 ; 4 à 6 ; 6 à 10 ; 10 m et plus), `tir_gardien.pas_en_fermeture`, `tir_gardien.pas_en_sortie`, `tir_gardien.ballons_pris_en_sortie` (tous relevés règles allumées ou éteintes ; éteintes, ceux qui dépendent d'une règle valent 0 et tous les tirs sont « hors carte ») ; `anomalies_techniques`, `but_sans_tir`, `tirs_sans_estimation`.

**Notes du porteur, chantier 3 (codé le 2026-12-21)** : *tel que codé* : les champs sont écrits dès que R140 est allumée (pas pour le tir ni le dégagement) ; `attente_de` est un texte, l'option qui donne N* (par exemple `passe_sol 9`), pas un numéro seul ; le centre porte en plus `remise` (texte `9 vers 10` : J1 vers J2 de R146, ou rien) ; compteurs écrits, par match : `valeur_du_jeu.decisions`, `.evaluee.<option>`, `.choisie.<option>`, `.temporisations_par_attente`, `.tirs`, `.tirs_hors_surface`, `.tirs_a_la_premiere_decision`, `.tirs_de_repli`, `.composante_au_tir.<composante>`, et pour le coût `.lieux_evalues`, `.chances_de_lieu`, `.chances_de_la_perte`, `.lectures_sans_candidat`, `.lectures_avec_candidat` (les dribbles tentés et gagnés se lisent dans `duel_sol.dribble.<issue>`, déjà comptés). Les neuf clés de `regles_allumees` : `unite_de_but`, `lieu_lit_la_defense`, `course_libre`, `perte_lue`, `attente_du_demarquage`, `dribble_comme_le_duel`, `centre_aile_libre`, `conduite_le_long_de_l_aile`, `sans_tir_de_repli`. Situations S88 à S94 : 23 fichiers, 253 situations en tout. Texte de la proposition : avec R140 et R141 allumées, chaque option notée porte en plus `q` (probabilité, Q(D, t_D)), `t_d` (s), `composante` (`tir`, `course` ou `fond`), `course_libre` (m, entier, s de R142), `presseur` (numéro de l'adversaire projeté par Π, ou rien), `q_adv` (probabilité) ; la temporisation porte aussi `n_etoile` (probabilité, ou rien) et `attente_de` (numéro du partenaire qui le donne). Les passes évaluées sur la photo avancée Φ (R144) ne sont **pas** des options : elles n'entrent ni dans la liste des options, ni dans les tirages de R48 et de R104. Compteurs nommés (hors journal), sous `valeur_du_jeu.*` : options évaluées et choisies par type (dont `dribble`, `centre`, `conduite_aile`, `temporisation_par_attente`), tirs hors surface, tirs à la première décision, composante de Q au tir, dribbles tentés et réussis (le reste se lit dans les mesures de passes ci-dessus).

**Compteurs du lot de corrections du diagnostic (codé le 2026-12-21)**, hors journal, par match, préfixe `corrections.` ; tenus aussi lot éteint (mêmes mesures sur le jeu d'avant) : `regles_allumees` (1 si une des six l'est), `sortie_gardee` (1 si R161 l'est : seulement avec `--avec-sortie-gardee` ou la clé `sortie_gardee` d'une situation, depuis qu'elle est hors du groupe) ; (a) `changements.<cause>` avec cause parmi `cas_c`, `depasse`, `r123`, `mieux_place`, `r119`, `rang_perdu`, `cas_e`, `devance_de_peu`, `en_vol`, `autre` (une seule cause par changement du désigné en place sur le même porteur, cherchée dans cet ordre : en vol, (c), dépassé, R123, nettement mieux placé, puis, R161 éteinte seulement, R119, rang perdu, cas (e), devancé de peu), `changements_d_un_depasse`, `changements_d_un_depasse_vers_un_depasse`, `changements_entre_voisins` (deux membres voisins de la ligne), `echanges_rapides_entre_voisins` (le quitté était désigné depuis 10 pas ou moins), `bascules_de_la_ligne_de_r123` ; (b) `pas_porteur_libre_pres_de_la_surface` (équipes-pas où la condition de R160 est vraie), `designations_de_rang_3`, `porteurs_fermes`, `distances_a_la_fermeture_cm` (somme), `porteurs_fermes_dans_la_surface`, `tirs`, `defenseur_au_tir_tranche_<0 à 4>` (moins de 2 m, 2 à 4, 4 à 6, 6 à 8, 8 m et plus), `tirs_defenseur_proche` (2 m ou moins) ; (c) `non_cadres`, `non_cadres_au_dessus`, `tirs_estimes_bande_<0 à 4>`, `p_estime_bande_<b>_millioniemes`, `p_exact_bande_<b>_millioniemes` (sommes, par bande de distance du tableau de la section 4 du rapport) ; (d) `lectures_bonnes`, `lectures_mauvaises`, `arrets_bonne_lecture`, `arrets_mauvaise_lecture`, `tirs_juges_sans_lecture`, `arrets_sans_lecture`. Le rapport les rend en quatre lignes (a) à (d) sous « Corrections du diagnostic (R158 à R163 ; compteurs hors journal, des signaux, jamais des cibles) », section 8. Dossier du lot : suffixe `-corrections-du-diagnostic` avant `-graines-…` ; avec `--avec-sortie-gardee`, `-corrections-du-diagnostic-sortie-gardee`.

**Compteurs du chantier 5, « contacts et duels » (codé le 2026-12-21)**, hors journal, par match, préfixe `contacts.` ; tenus aussi chantier éteint (mêmes mesures sur le jeu d'avant) ; la Physique les remplit seule : `regles_allumees` (1 si une des quatre l'est), `regle.r170` à `regle.r173` (1 par règle allumée) ; (a) `tetes_avec_duel`, `tetes_sans_duel` (les lignes `tete`), `hauteurs_des_tetes_cm` (la somme des hauteurs du ballon aux têtes jouées), `contacts_refuses_par_la_portee` (R170 allumée : les vols où un contact de la tête que la fenêtre commune de `ballon.hauteur_tete` donnait n'a pas lieu à ce point, ou a lieu plus tard, parce que le ballon y est au-dessus de la portée du joueur ; un par vol au plus) ; (b) `vols_disputes` (les vols où R57 envoie un joueur de chaque équipe, comptés à leur premier pas disputé), `envoyes_deplaces` (R171 : les envoyés dont le point devient celui du premier contact), `envoyes_deplaces_en_duel` (parmi eux, ceux qui prennent part à un duel aérien sur ce vol) ; (c) `fautes.<type>` avec type parmi `tacle` (R82), `dribble` (R172), `aerienne` (R173), `fautes_zone.<zone>` avec zone parmi `tiers_defensif`, `milieu`, `tiers_offensif` (le lieu de la faute par tiers de terrain, **vu de l'équipe du fautif** ; une limite de tiers est rangée au milieu), `fautes_dans_la_surface` (commises dans la surface du fautif : coup franc ramené sur la limite, aucun penalty), `fautes_de.A`, `fautes_de.B` (l'équipe du fautif), `dribbles_seuls` (duels au sol nés d'un dribble sans tacle : ceux où R172 fait tirer l'arbitre), `duels_avec_tacle` ; (d) `duels_aeriens` (lignes `duel` de sorte `aerien`, faute comprise), `duels_aeriens_gagnes.A`, `.B`. Le compteur (e) de la spécification, le coût, est la durée du match ou du lot, que la commande écrit. Bloc écrit par `RenduDuLotDifferencie.ContactsEtDuels` (le même pour un match et pour un lot).

**Dispersion** : pour chaque métrique par match, la moyenne, l'écart-type de l'échantillon (n - 1) et la demi-largeur 1,96 x écart-type / racine de N. Les fréquences portent l'intervalle de Wilson à 95 % de `specs/equilibrage/wilson.py` (même formule, z = 1,96), avec sa réserve : les essais d'un même match ne sont pas indépendants.

**Fichiers** : `sorties/lots/lot-agents-differencie-graines-<première>-a-<dernière>/rapport.txt` (le rapport) et `matchs.csv` (séparateur « ; », une ligne par match : graine, empreinte, puis une colonne par métrique de la section « Dispersion »).
