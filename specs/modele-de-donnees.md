# Modèle de données commun

Tenu par le concepteur technique (`design-technique`). Créé le 2026-12-10, à la relecture de `specs/moteur-de-match/01-etapes-1-2.md` (« la spécification »).

**À lire avant tout.**

- Ce fichier dit quels mots et quels champs existent, avec leur type et leur plage, pour que la même chose porte le même nom partout. Il ne contient **aucune règle du jeu** (elles sont dans les spécifications) et **aucune valeur d'équilibrage** (elles sont dans la spécification, puis dans les fichiers de réglage).
- **État : proposition.** Il décrit la spécification telle qu'elle a été relue le 2026-12-10. Elle n'est pas validée par Raphaël. Ce qui dépend d'une de ses questions est marqué `[Q1]` à `[Q7]` ou `[AV]`, comme dans la spécification.
- **Rien n'est codé.** Les dossiers `jeu/donnees/…` cités ici n'existent pas encore.
- Quand la spécification ne dit pas une chose, ce fichier écrit **« À PRÉCISER »** et renvoie au point de la note de relecture (en tête de la spécification). Il ne comble rien.
- Les enveloppes (entrée du match, lignes du journal, forme des fichiers) appartiennent au plan technique (`technique/plan-technique.md`, version 0.3). Elles sont recopiées ici pour mémoire : en cas d'écart, le plan fait foi.
- Tous les champs des joueurs sont cachés au joueur du jeu final (chapitre 1 du doc, « aucune vérité affichée »).

## 1. Conventions d'écriture

| Sujet | Convention | D'où elle vient |
|---|---|---|
| Noms de champs, de valeurs, de genres | Minuscules, sans accent, mots séparés par `_` (`placement_defensif`, `ballon_mort`) | Usage de la spécification |
| Noms de fichiers et de scénarios | Minuscules, mots séparés par `-` (`base-442`, `equipe-a`) | Usage de la spécification |
| Gestes | Majuscules (`PASSER`) | Plan technique, liste d'actions |
| Valeurs de réglage | `domaine.nom` (`passe.erreur_angle`) | Plan technique, « Réglages d'équilibrage » |
| Nombres dans les fichiers | Avec un point, jamais une virgule. La spécification, écrite en français, emploie la virgule : à convertir en créant les fichiers | Plan technique, « Données » |
| Temps | En pas. Dix pas par seconde. Le pas 0 est le coup d'envoi | Règle R1 ; plan technique |
| Distances, vitesses, accélérations | Mètres, mètres par seconde, mètres par seconde au carré | Spécification, « Données » |
| Angles | Degrés | Spécification |
| Taille d'un joueur | Centimètres | Spécification |

Types employés dans ce fichier : **entier**, **décimal**, **texte**, **oui ou non**, **liste**, **table** (clé → valeur), **point** (deux nombres entre crochets), **vide** (le champ existe mais ne porte rien).

## 2. Les mots communs

Un mot, un sens. Toute spécification à venir reprend ces mots tels quels.

| Mot | Sens | Défini par |
|---|---|---|
| pas | La plus petite unité de temps : un dixième de seconde | R1 |
| période | Une des deux moitiés du match. Elle dure un temps de **ballon en jeu** fixé, pas un temps d'horloge `[Q6]` | R4 |
| ballon en jeu | Les pas compris entre un événement `remise_en_jeu` et le `ballon_mort` suivant | R4, R66, R67 |
| équipe A, équipe B | Les deux équipes d'un match. Écrites `A` et `B` dans le journal | « Sortie » |
| numéro | L'identifiant d'un joueur dans son équipe, de 1 à 99. Les deux équipes peuvent avoir les mêmes numéros : un joueur se désigne donc par son équipe **et** son numéro | « Entrée : un joueur » |
| emplacement | Une des onze places de la tactique, de 1 à 11. Les photos et les rôles parlent d'emplacements ; la composition dit quel numéro occupe quel emplacement `[AV]` | « Entrée : une équipe », point 19 |
| joueur de champ | Tout joueur sauf le gardien | Notations |
| gardien provisoire | Le gardien des étapes 1 et 2. Remplacé à l'étape 7 | R68 à R74 |
| porteur | Le joueur qui tient le ballon (ballon `tenu`) | R11, R31 |
| possession | L'équipe du dernier joueur à avoir eu le ballon `tenu`. Mesurée en temps `[Q3]` | R17 |
| phase | L'état de jeu d'une équipe : `relance`, `attaque_placee`, `bloc_defensif`, `phase_arretee` `[AV]` | R18 |
| zone | Une des vingt cases du terrain : quatre hauteurs, cinq couloirs `[AV]` | R20 |
| photo | La position des onze emplacements pour une zone de ballon et un état de possession | R21 ; chapitre 6 |
| rôle | Un jeu de seize curseurs. Chaque emplacement en a trois : `relance`, `attaque_placee`, `defense` | R19 ; chapitre 6 |
| curseur | Un réglage d'un rôle, à cinq crans `[AV]` | Notations |
| consigne | Un réglage collectif de l'équipe, par phase | Chapitre 6 |
| cran | La valeur d'un curseur ou d'une consigne : 1 à 5, 3 neutre `[AV]` | Notations |
| ligne défensive, meneur | Les joueurs de champ les plus bas de la photo de référence, et celui qui fixe leur hauteur `[AV]` | R22 |
| défenseur désigné | Le joueur sans ballon qui sort sur le porteur (étape 2) | R75 |
| geste | Ce qu'un joueur tente avec le ballon ou contre un adversaire. Une tentative, jamais un résultat | Plan technique ; R87 |
| motif | Pourquoi un joueur se déplace. Écrit pour comprendre le match, sans effet sur la physique | Plan technique ; R87 |
| duel | Une confrontation directe entre deux adversaires pour le ballon, résolue en une fois `[Q2]` | R81, R85 |
| remise en jeu | Le retour du ballon en jeu après un ballon mort `[Q4]` | R65 à R67 |
| valeur de réglage | Un nombre nommé dont une règle a besoin. Ni un seuil de test, ni un fait du football | « Les valeurs de réglage du moteur » |
| seuil | La fourchette ou le sens attendu d'un test. Vit dans `specs/equilibrage/`, jamais dans une règle | Plan technique |
| empreinte | La courte suite de caractères qui prouve que deux matchs sont identiques | Plan technique |

## 3. Les repères

| Repère | Axes | Plage | Sert à |
|---|---|---|---|
| Terrain (journal) | `[x, y]`. Origine au centre du terrain. x suit la longueur, y la largeur. Au centimètre | x de −52,5 à +52,5 ; y de −34 à +34 | Toute position écrite dans le journal |
| Équipe (règles, tactiques) | `[u, v]`. u est la distance à sa propre ligne de but. v est la position en largeur, positive à droite quand on regarde le but adverse | u de 0 à 105 ; v de −34 à +34 | Les photos, les règles |
| But (tir) | `[y, h]`. y est l'écart au centre du but, h la hauteur | y sans limite ; h à partir de 0 | `point_vise` et `franchit` d'un tir |

- **Passage du terrain à l'équipe, en longueur :** u = 52,5 + `sens` × x, où `sens` (+1 ou −1) est celui de l'équipe dans le dernier événement `debut_de_periode`.
- **Passage en largeur (v ↔ y) : À PRÉCISER** (note de relecture, point P1). La spécification ne donne ni la formule, ni le signe de y dans le repère du but, ni le sens de rotation retenu dans ses exemples.
- **Dimensions fixes du terrain** (ce ne sont pas des valeurs de réglage) : 105 × 68 ; ligne médiane à u = 52,5 ; but de 7,32 sur 2,44 ; surface de réparation de 16,5 sur 40,32 ; point du six mètres à u = 5,5. Une situation de test peut déclarer un terrain plus petit.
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
| `positions` | table, emplacement → point `[u, v]` | Repère d'équipe. Les onze emplacements. La position du gardien est reçue et non lue (R73) |
| `variantes` | — | `null` à ces étapes (étape 5) |

**`reglages.roles`** : table, emplacement → trois rôles (`relance`, `attaque_placee`, `defense`), chacun portant les seize curseurs. Un curseur : entier, 1 à 5 `[AV]`.

| Curseur | Groupe (chapitre 6) | Lu à l'étape | Dans quel rôle | Règle |
|---|---|---|---|---|
| `rayon_liberte` | Sans le ballon, équipe en possession | 1 `[AV]` | `relance`, `attaque_placee` | R27 |
| `decrochage_profondeur` | idem | Non lu (étape 3) | — | — |
| `interieur_largeur` | idem | Non lu (étape 3) | — | — |
| `entre_les_lignes` | idem | Non lu (étape 3) | — | — |
| `entree_surface` | idem | Non lu (étape 3) | — | — |
| `soutien` | idem | Non lu (étape 3) | — | — |
| `risque_passe` | Balle au pied | 1 | `relance`, `attaque_placee` | R36 |
| `longueur_passe` | idem | 1 | `relance`, `attaque_placee` | R39 |
| `conduite` | idem | 1 | `relance`, `attaque_placee` | R44 |
| `dribble` | idem | 2 | `relance`, `attaque_placee` | R47 |
| `tir` | idem | 1 | `relance`, `attaque_placee` | R41 |
| `centre` | idem | 1 | `relance`, `attaque_placee` | R43 |
| `effort_pressing` | Équipe sans ballon | 2 | `defense` | R75, R76 |
| `serrage_marquage` | idem | 2 | `defense` | R78 |
| `agressivite_duel` | idem | 2 | `defense` | R80, R82 |
| `rigueur_replacement` | idem | 1 | `defense` | R28 |

À PRÉCISER (note de relecture, point P14) : les rôles de l'emplacement 1 (gardien) sont-ils obligatoires ; un curseur présent dans un rôle où il n'est pas lu est-il déclaré « non lu ».

**`reglages.consignes`** `[Q5]` pour toutes celles qui sont lues.

| Clé | Type | Plage | Lu à l'étape | Règle |
|---|---|---|---|---|
| `relance.type` | texte | `courte`, `mixte`, `longue` | 1 | R39 |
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

**Les autres clés de `reglages`**, toutes reçues et non lues à ces étapes, `null` si elles ne sont pas fournies : `philosophie`, `structure_de_securite`, `occupation`, `groupes_de_rotation`, `liens`, `circuits`, `regles_sur_mesure`, `plan_de_pressing`, `consignes_ciblees`, `gestion_du_match`, `coups_de_pied_arretes`, `plans_et_scenarios`. Leur forme sera fixée par la spécification de leur étape.

### 4.4 Scénario

Fichier : `jeu/donnees/scenarios/`. Un scénario dit quelles équipes jouent et avec quelles tactiques ; il ne fixe pas les graines (plan technique). **Sa forme n'est fixée ni par le plan ni par la spécification : À PRÉCISER avec la Technique.**

| Nom | Contenu | Nommé par |
|---|---|---|
| `base` | `equipe-a` contre `equipe-b`, tactique `base-442` des deux côtés | La spécification |
| `bloc-hauteur-1`, `bloc-hauteur-5`, `compacite-1`, `compacite-5`, `bloc-large`, `bloc-etroit`, `relance-courte`, `relance-longue`, `tirs-de-loin-1`, `tirs-de-loin-5`, `largeur-1`, `largeur-5`, `agressivite-1`, `agressivite-5` | `base`, avec une seule ligne changée dans la tactique de l'équipe A | La liste des tests (`specs/equilibrage/01-tests-decidables-etapes-1-2.md`) |

Tactiques d'essai que la liste des tests ajoute : `base-442-etroit`, `base-442-large` (convention M6 de cette liste).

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

**Ce fichier ne recopie pas les valeurs** : elles vivent dans la spécification (tableau « Les valeurs de réglage du moteur »), puis dans le fichier de réglages, tenu par l'Équilibreur. Deux copies finiraient par se contredire. Ici, seulement les domaines et leur compte, pour contrôle : **179 valeurs, 32 domaines.**

| Domaine | Nombre | Domaine | Nombre | Domaine | Nombre |
|---|---|---|---|---|---|
| `match` | 1 | `valeur` | 3 | `degagement` | 4 |
| `bornes` | 2 | `pression` | 1 | `dribble` | 6 |
| `deplacement` | 4 | `decision` | 7 | `anticipation` | 1 |
| `ballon` | 7 | `passe` | 19 | `chasse` | 1 |
| `phase` | 2 | `execution` | 3 | `remise` | 2 |
| `ligne` | 1 | `tir` | 21 | `gardien_provisoire` | 8 |
| `bloc` | 3 | `centre` | 8 | `defense` | 14 |
| `progression` | 1 | `conduite` | 7 | `marquage` | 3 |
| `placement` | 7 | `temporisation` | 1 | `tacle` | 3 |
| `controle` | 13 | `vision` | 4 | `faute` | 5 |
| `duel_sol` | 10 | `duel_aerien` | 7 | | |

Unités employées : pas, m, m/s, m/s², s, degrés, nombre, joueurs, « part » (nombre sans unité), « part par m », « part par m/s », « note » (unité de la note d'une option), « note par m ».

### 4.7 Situation de test

Dossier prévu par le plan technique : `jeu/tests/situations/`. La spécification en nomme 39 (S01 à S39) et dit ce qu'une situation doit pouvoir imposer (demande 4 à la Technique) : dimensions du terrain ; une partie seulement des joueurs ; positions et vitesses de départ ; état du ballon et porteur ; joueurs « figés » ; premier geste « forcé » ; ballon ou joueurs déplacés par la situation ; durée.

**Aucun champ n'est encore nommé, et aucune position de départ n'est chiffrée : À PRÉCISER** (note de relecture, point P12).

## 5. Ce que le moteur retient d'un pas à l'autre

La spécification ne nomme pas ces champs, sauf ceux qu'elle demande dans les lignes `trame` (demande 3 à la Technique). Les autres sont listés en mots, pour que le développeur n'en oublie pas ; leur nom dans le code revient à la Technique.

| Objet | Ce que les lignes `trame` doivent porter (demande 3) | Ce que les règles obligent en plus à retenir |
|---|---|---|
| Ballon | Position au sol, hauteur, état (`tenu`, `libre`, `mort`), numéro du porteur | Vitesse ; nombre de retombées (R14) ; dernier joueur à l'avoir touché et depuis combien de pas (R58, R60, R64) ; s'il s'agit d'un tir (R58, R70) ; partenaire visé (R57) ; joueurs signalés hors-jeu (R62) ; événement à issue différée en cours (R60) |
| Joueur | Position, motif, geste tenté | Vitesse ; cible et allure (R8) ; délais en cours : réaction (R57), contrôle raté (R58), élimination (R84), duel récent (R84), prochaine décision (R31) |
| Équipe | — | En possession ou non (R17) ; phase (R18) ; ligne défensive et meneur, calculés au coup d'envoi (R22) ; défenseur désigné et place qu'il a quittée (R75, R79) ; sens d'attaque (R5) |
| Match | — | Période ; compteur de ballon en jeu (R4) ; remise en attente : type, lieu, équipe, tireur (R65) |
| Hasard | — | Trois flux : `decision`, `physique`, `arbitre` (R3) |

## 6. La sortie : le journal du match

Enveloppe fixée par le plan technique : un fichier texte, un objet JSON par ligne, quatre sortes de lignes reconnues par leur champ `type` (`entete`, `trame`, `evenement`, `fin`). **Le journal ne contient aucune statistique.**

### 6.1 L'en-tête

Champs du plan technique : `format`, `version_format`, `moteur`, `graine`, `pas_par_seconde`, `terrain`, `equipes` (nom et joueurs avec leur numéro), `fournit`, `reglages_tactiques_non_lus`, `empreintes`.

| Ce dont la spécification ou la liste des tests a besoin | Présent dans l'en-tête du plan ? |
|---|---|
| La liste des réglages tactiques non lus (R88) | Oui. Forme des noms : À PRÉCISER (P14) |
| Qui est le gardien de chaque équipe (tests `EXE`, pour l'écarter des « joueurs de champ ») | **Non.** À demander à la Technique (T3) |
| Les numéros de la ligne défensive et du meneur de chaque équipe (R22 ; test `SOU-C4a`) | **Non.** À demander à la Technique (T2) |
| Les trois valeurs `valeur.*`, pour le calque « valeur du terrain » de la visionneuse (R34) | **Non.** La visionneuse ne lit que le journal (T6) |

### 6.2 Les lignes `trame`

Une par pas, moteur à agents seulement. Le plan technique y met : `pas`, la position du ballon (au sol et en hauteur), la position de chaque joueur. La spécification demande en plus (demande 3) : pour chaque joueur, son motif et le geste tenté ; pour le ballon, son état et le numéro du porteur. La façon de désigner un joueur dans une trame (équipe et numéro) est à fixer par la Technique.

### 6.3 Les champs communs à tout événement

| Champ | Type | Plage | Origine |
|---|---|---|---|
| `pas` | entier | 0 et plus. Pour un événement à issue différée : le pas de son début | Plan technique |
| `genre` | texte | Un des dix-sept genres de 6.4 | Plan technique |
| `joueur` | entier ou vide | 1 à 99 | Plan technique |
| `position` | point `[x, y]` ou vide | Repère du terrain, au centimètre | Plan technique |
| `issue` | texte | Selon le genre | Plan technique |
| `equipe` | texte ou vide | `A`, `B` | Ajout de la spécification (demande 1). **De qui est-ce l'équipe quand le tableau ne le dit pas : À PRÉCISER (P13)** |

### 6.4 Les dix-sept événements

« Moteurs » : **Commun** (existe aussi dans le repli par zones, positions à la zone près) ou **Agents** (moteur à agents seulement).

**`debut_de_periode`** — Commun — étape 1 — R5

| Champ | Type | Valeurs |
|---|---|---|
| `joueur`, `position` | vide | — |
| `issue` | texte | `periode_1`, `periode_2` |
| `sens` | table, équipe → entier | +1 (attaque vers les x croissants) ou −1. Forme exacte : À PRÉCISER (P13) |
| `engagement` | texte | `A`, `B` |

**`fin_de_periode`** — Commun — étape 1 — aucune règle ne dit quand il est écrit : À PRÉCISER (P13)

| Champ | Type | Valeurs |
|---|---|---|
| `joueur`, `position` | vide | — |
| `issue` | texte | `periode_1`, `periode_2` |

**`phase`** — Commun — étape 1 — R18 `[AV]`

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | vide | — |
| `position` | point | Le ballon |
| `issue` | texte | `relance`, `attaque_placee`, `phase_arretee` : la phase de l'équipe en possession |
| `equipe` | texte | L'équipe en possession |

**`possession`** — Commun — étape 1 — R17, R66

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | entier ou vide | Celui qui obtient le ballon ; vide sur une remise |
| `position` | point | Le ballon |
| `issue` | texte | La cause : `interception`, `tacle` (étape 2), `ballon_libre`, `gardien`, `remise` |
| `equipe` | texte | L'équipe qui gagne le ballon |
| `perdue_par` | entier | Numéro du dernier porteur de l'autre équipe |

**`passe`** — Commun, sauf `point_vise` (Agents) — étape 1 — R37, R38, R52, R53, R60

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | entier | Le passeur |
| `position` | point | Le départ |
| `issue` | texte | `recue`, `interceptee`, `contree`, `sortie`, `hors_jeu`, `sans_suite` |
| `vise` | entier | Numéro du partenaire visé |
| `point_vise` | point `[x, y]` | Agents seulement |
| `trajectoire` | texte | `sol`, `lobee` |
| `remise` | texte | `non`, `coup_d_envoi`, `touche`, `six_metres`, `coup_franc` |
| `arrivee` | point `[x, y]` | Lieu du premier contact ou de la sortie |
| `touche_par` | numéro et équipe, ou vide | Premier joueur à toucher le ballon ; vide en cas de sortie. Forme : À PRÉCISER (P13) |
| `pas_fin` | entier | Pas de l'issue |

**`centre`** — Commun, sauf `point_vise` (Agents) — étape 1 — R43, R53, R60. Comme `passe`, sans `vise` ; `remise` vaut toujours `non`.

**`degagement`** — Commun, sauf `point_vise` (Agents) — étape 1 — R46, R53, R60. Comme `centre` ; `issue` sans `hors_jeu`.

**`controle`** — Agents — étape 1 — R58, R59, R70

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | entier | Celui qui tente |
| `position` | point | Le joueur |
| `issue` | texte | `reussi`, `rate` |
| `nature` | texte | `reception`, `interception`, `ballon_libre` |

**`conduite`** — Commun — étape 1 — R44, R61. Quand elle « se termine » : À PRÉCISER (P9)

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | entier | Le porteur |
| `position` | point | Le départ |
| `issue` | texte | `terminee` |
| `arrivee` | point `[x, y]` | — |
| `pas_fin` | entier | — |

**`tir`** — Commun, sauf `point_vise` et `franchit` (Agents) — étape 1 — R40 à R42, R54 à R56

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | entier | Le tireur |
| `position` | point | Le lieu du tir |
| `issue` | texte | `cadre`, `non_cadre`, `contre`. **`sans_suite` est cité dans « Cas limites » et absent du tableau : À PRÉCISER (P4)** |
| `point_vise` | point `[y, h]` | Repère du but. Agents seulement. Même nom que dans `passe`, autre forme : voir section 8 |
| `franchit` | point `[y, h]` | Où la trajectoire franchit ou aurait franchi la ligne de but. y sans limite, h à partir de 0. Agents seulement |
| `contre_par` | numéro et équipe, ou vide | Le contreur |
| `pas_fin` | entier | — |

**`arret`** — Commun — étape 1 — R69. Dépend du gardien provisoire : hors des tests.

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | entier | Le gardien provisoire |
| `position` | point | Le gardien |
| `issue` | texte | `capte` |

**`but`** — Commun — étape 1 — R64. Hors des tests.

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | entier | Le dernier joueur à avoir touché le ballon |
| `position` | point | Le point de la ligne franchi |
| `issue` | texte | `valide` |
| `equipe` | texte | L'équipe qui marque |

**`duel`** — Commun — étape 2 — R81 à R86 `[Q2]`

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | entier | Le vainqueur |
| `position` | point | Le lieu du duel |
| `issue` | texte | Au sol : `ballon_gagne`, `defenseur_elimine`, `faute` `[Q1]`. Aérien : `tete_gagnee` |
| `type` | texte | `sol`, `aerien`. **Ce nom heurte le champ `type` des lignes du journal : voir section 8** |
| `perdant` | entier | — |
| `porteur`, `defenseur` | entier | Duel au sol seulement |
| `declencheur` | texte | `tacle`, `dribble`, `tacle_et_dribble`, `tete` |

**`faute`** — Commun — étape 2 — R82 `[Q1]`

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | entier | Le fautif |
| `position` | point | Le lieu |
| `issue` | texte | `coup_franc` |
| `victime` | entier | — |

**`hors_jeu`** — Agents — étape 1 — R62 `[AV]`

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | entier | Le joueur signalé |
| `position` | point | Sa position au pas de la frappe |
| `issue` | texte | `coup_franc` |

**`ballon_mort`** — Commun — étape 1 — R63, R66

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | entier ou vide | Le dernier joueur à avoir touché le ballon ; vide en fin de période |
| `position` | point | Le lieu de la sortie ou de l'infraction |
| `issue` | texte | `touche`, `sortie_de_but`, `but`, `faute` `[Q1]`, `hors_jeu`, `fin_de_periode` |
| `equipe_remise` | texte ou vide | `A`, `B` ; vide en fin de période |

**`remise_en_jeu`** — Commun — étape 1 — R65, R67 `[Q4]`

| Champ | Type | Valeurs |
|---|---|---|
| `joueur` | entier | Le tireur |
| `position` | point | Le ballon |
| `issue` | texte | `jouee` |
| `type` | texte | `coup_d_envoi`, `touche`, `six_metres`, `coup_franc`. Même remarque que pour `duel` |

### 6.5 La ligne `fin`

Fixée par le plan technique : le nombre de pas, de trames et d'événements, et l'empreinte du match.

## 7. Les listes fermées

| Liste | Valeurs | Où |
|---|---|---|
| État du ballon | `tenu`, `libre`, `mort` | R11 |
| Phase d'une équipe | `relance`, `attaque_placee`, `bloc_defensif`, `phase_arretee` (la transition n'existe pas avant l'étape 4) | R18 |
| État de possession d'une photo | `avec_ballon`, `sans_ballon` | R21 |
| Rôles d'un emplacement | `relance`, `attaque_placee`, `defense` | R19 |
| Trajectoire | `sol`, `lobee` | R87 |
| Type de relance | `courte`, `mixte`, `longue` | R39 |
| Type de remise | `coup_d_envoi`, `touche`, `six_metres`, `coup_franc` | R65 |
| Gestes, étape 1 | `PASSER`, `TIRER`, `CONDUIRE`, `TEMPORISER`, `DEGAGER`, `CENTRER`, `CONTROLER`, `ARRETER` | R87 |
| Gestes, étape 2 | `DRIBBLER`, `TACLER`, `DISPUTER_DE_LA_TETE` | R87 |
| Motifs, étape 1 | `placement`, `demarquage`, `reception`, `interception`, `ballon_libre`, `remise`, `gardien` | R87 |
| Motifs, étape 2 | `cadrage`, `coupe_ligne`, `pressing`, `alignement`, `marquage`, `couverture`, `elimine` | R87 |
| Flux de hasard | `decision`, `physique`, `arbitre` | R3 |
| Moteurs | `factice`, `agents`, `zones` | Plan technique |
| Positions fournies par un moteur | `continues`, `par_zone`, `aucune` | Plan technique |

## 8. Les mots employés dans plusieurs sens

C'est le contrôle propre à ce fichier : un même mot ne doit pas désigner deux choses dans un même endroit.

| Mot | Ses sens | Gênant ? |
|---|---|---|
| `type` | Champ qui distingue les lignes du journal (plan technique) ; champ propre de `duel` ; champ propre de `remise_en_jeu` ; clé `relance.type` de la tactique | **Oui pour le journal.** Une ligne d'événement porterait deux champs `type`. À régler entre `design-tactique` et la Technique avant le code (P13). La liste des tests lit `type` dans `NSO-C8` et `NSO-C10` |
| `point_vise` | `[x, y]` sur le terrain pour `passe`, `centre`, `degagement` ; `[y, h]` dans le but pour `tir` | **Oui.** Même nom, deux formes. À régler par `design-tactique` (P13) |
| y | Largeur dans le repère du terrain ; écart au centre du but dans le repère du but | À surveiller : le signe du second n'est pas défini (P1) |
| `equipe` | Équipe du `joueur` (sens général, non écrit) ; équipe en possession (`phase`) ; équipe qui gagne le ballon (`possession`) ; équipe qui marque (`but`) | À préciser en une phrase (P13) |
| `bloc.…`, `progression.…` | Consignes de la tactique (`bloc.hauteur`) et valeurs de réglage du moteur (`bloc.decalage_hauteur`) | Non : deux fichiers différents, aucun nom en double. À ne pas mélanger |
| `passe`, `tir`, `controle`, `dribble` | Attribut du joueur ; genre d'événement ou curseur de rôle ; domaine de valeurs de réglage | Non : le fichier où le mot apparaît dit lequel |
| `centre`, `conduite` | Curseur de rôle ; genre d'événement ; domaine de valeurs | Non, même raison |
| `remise` | Champ de `passe` ; cause d'une `possession` ; motif de déplacement ; domaine de valeurs | Non, même raison |
| `touche` | Type de remise ; issue de `ballon_mort`. Et `touche_par` : « touché par » | Non, mais `touche_par` se lit mal : à garder en tête |
| `relance` | Phase ; rôle ; groupe de consignes | Non : c'est voulu, les trois vont ensemble |
| `ballon_libre` | Cause d'une `possession` ; nature d'un `controle` ; motif | Non |
| `interception` | Cause d'une `possession` ; nature d'un `controle` ; motif | Non |

## 9. Points ouverts du modèle

Ils reprennent la note de relecture en tête de la spécification. Tant qu'ils sont ouverts, les lignes concernées de ce fichier sont provisoires.

| Point | Ce qui manque au modèle | À qui |
|---|---|---|
| P1 | Passage v ↔ y, signe de y dans le repère du but, sens des angles | `design-tactique` |
| P4 | `sans_suite` dans les issues de `tir` | `design-tactique` |
| P9 | Quand un événement `conduite` est écrit | `design-tactique` |
| P12 | Champs d'une situation de test, positions de départ | `design-tactique`, puis la Technique |
| P13 | Sens de `equipe` ; forme de `sens`, `touche_par`, `contre_par` ; champ `type` ; `point_vise` ; `fin_de_periode` | `design-tactique`, puis la Technique |
| P14 | Forme de `reglages_tactiques_non_lus` ; rôles de l'emplacement 1 | `design-tactique`, puis la Technique |
| T1 | Définition de la « ligne du milieu » | `design-tactique` |
| T2, T3, T6 | Ligne défensive et meneur, gardien, valeurs `valeur.*` : absents du journal | `design-tactique`, puis la Technique |
| — | Forme d'un fichier de scénario | La Technique |

## 10. Comment vérifier ce fichier

Rien n'est lançable. Trois contrôles à la lecture, faisables par Raphaël.

1. Ouvrir la spécification, tableau « Entrée : un joueur » : on doit y retrouver les dix-sept champs de la section 4.1, avec les mêmes noms et les mêmes plages.
2. Ouvrir la spécification, tableau « Sortie : les événements du journal » : dix-sept lignes ; chaque `genre` et chaque champ entre accents graves doit se retrouver tel quel dans la section 6.4.
3. Dans la spécification, tableau « Les valeurs de réglage du moteur » : compter les lignes dont le nom commence par `tir.` ; on doit en trouver 21, comme dans la section 4.6. Même contrôle avec `passe.` (19) et `defense.` (14).

## 11. Tenue

| Date | Ce qui a changé | Spécification relue |
|---|---|---|
| 2026-12-10 | Création | `specs/moteur-de-match/01-etapes-1-2.md` |
