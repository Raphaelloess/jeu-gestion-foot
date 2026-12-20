# Audit du moteur de match : pourquoi il ne joue pas au football (2026-12-20)

**Nature du travail.** Lecture du code du moteur (C#, `jeu/src/Match.Agents*`), lecture du fichier de réglages (`jeu/donnees/reglages/agents.json`, 191 valeurs), analyse du journal et des notes du porteur du match de graine 42, et **essais de confirmation sur une copie du dépôt dans `/tmp`**. Aucun fichier du dépôt n'a été modifié, aucun test modifié. Les essais changent un réglage ou six lignes de code **dans la copie, pour diagnostiquer une cause, jamais pour proposer une valeur** : un chiffre qui bouge prouve qu'un mécanisme pèse, il ne dit pas où le régler.

**Conventions de certitude.** *Confirmé* = lu dans le code et vérifié par une mesure ou un essai. *Probable* = lu dans le code, cohérent avec les mesures, pas isolé par un essai. *Hypothèse* = vraisemblable, il manque une expérience (indiquée).

**Chiffres de base** (mes mesures, scénario `base`, graines 1 à 20, programme tel que livré) : 33,2 buts, 112 tirs (64 cadrés), 1 421 passes dont 173 interceptées, 3,1 fautes (les deux équipes), 7 duels aériens, 54 têtes, 770 conduites. Le bilan du 20/12 (195 matchs) donne 33,7 / 113 / 1 405 / 1,6 par équipe / 6,7 : c'est cohérent. Les écarts de moins de 10 % entre deux essais de 20 graines ne sont pas significatifs.

---

## PARTIE 1 : DIAGNOSTIC EXÉCUTIF

### État réel du moteur

Le moteur est une **très bonne infrastructure de simulation** (déterminisme, journal, tests, outils de mesure) qui porte une **intelligence de jeu encore rudimentaire** : ce que les joueurs « comprennent » du football se résume à une carte de valeur qui monte vers le but adverse, un seul défenseur qui réagit au porteur, et un gardien provisoire. Les défauts ne sont pas des bugs : le moteur fait exactement ce que les règles écrites lui demandent. C'est le contenu des règles qui produit du ping-pong de passes verticales suivi d'un tir ouvert.

### Les cinq problèmes les plus importants

1. **La défense ne réagit qu'à un ballon « tenu ».** Pendant le vol d'une passe, personne n'est désigné pour presser le receveur ; la désignation ne naît qu'à la réception, et le porteur décide 0,2 s plus tard. Le pressing est donc physiquement en retard sur la première touche, par construction. *Confirmé* (code + essai : sortir sur le receveur dès la frappe divise les tirs par 1,8 et les buts par 1,8).
2. **La valeur d'un lieu ne dépend que de la distance au but** (`ValeurDuLieu`, `LePorteurDecide.cs`), jamais de la défense. Le porteur monte donc le terrain en ligne droite (63 % de passes vers l'avant, 7 % vers l'arrière, 9 changements d'aile), n'a aucune raison d'ouvrir le jeu, d'attendre, de centrer, de dribbler. Le code le dit lui-même (commentaire de R113). *Confirmé*.
3. **Le tir est quasi déterministe côté physique.** Il vise toujours le coin éloigné du gardien à 1 m du poteau, avec 4° d'écart-type, face à un gardien provisoire dont la portée (2,1 m) dépasse à peine ce coin : le nombre de buts passe de 33 à 2 selon deux réglages du gardien. Le 30 % de buts par tir n'est pas une question de décision, c'est une géométrie. *Confirmé* (essais).
4. **La défense collective est une table de formation plus un seul acteur.** Les positions viennent de 40 « photos » par zone du ballon, corrigées par un marquage partiel (30 % du chemin), une couverture partielle (50 %) et un seul défenseur désigné. Le motif « fermeture de l'axe » représente 0,4 % des pas de défenseur, « cadrage » 6,4 %. *Confirmé* (mesure du journal).
5. **Les contacts n'existent que par le tacle du défenseur désigné.** Les fautes ne sont tirées que dans un duel qui contient un tacle (`DuelsAuSol.cs`, R82) ; il n'y a ni faute de maillot, ni charge, ni faute aérienne. Les duels aériens exigent deux joueurs adverses à 1,5 m du chemin du ballon, alors que la course au ballon n'envoie qu'un joueur par équipe. *Confirmé* (code ; essai : rayon aérien 1,5 → 4 m donne 43 duels au lieu de 7).

### Causes architecturales dominantes

- **C-A, le temps** : la défense est gouvernée par l'état « ballon tenu », l'attaque par l'état « ballon reçu + 2 pas ». Les deux horloges ne se recouvrent jamais.
- **C-B, le monde du porteur** : une carte de valeur aveugle à la défense, des options de même échelle mais d'unités différentes (un but vaut 1,0, un lieu vaut au plus 0,3), pas de valeur de conservation ni de patience.
- **C-C, une défense « par exceptions »** : une formation statique, un acteur actif, et une pile de correctifs locaux (R75 à R125, 24 interrupteurs) qui se réparent les uns les autres.
- **C-D, la physique du dénouement** (tir, gardien, tête, tacle) a été écrite pour fonctionner, pas pour être réaliste, et le gardien est explicitement provisoire.
- **C-E, les conditions de test** : 22 joueurs tous à 50 partout, même tactique, donc 50/50 de possession et aucune variété à attendre.

### Qualité de l'architecture actuelle

| Domaine | Note | Pourquoi |
|---|---|---|
| Infrastructure (boucle, photo unique par pas, hasard par flux, journal, empreintes) | **A** | Même photo pour tous les joueurs, flux de hasard séparés, interrupteur par règle. Rien à refondre. |
| Physique du ballon et du mouvement | **B** | Cohérente, mais les dénouements (tir, gardien, contact) sont des approximations. |
| Décision du porteur | **C** | Propre à lire, mais mal fondée : valeur par distance au but, pas de contexte collectif. |
| Défense collective | **C−** | Un acteur actif, empilement de rustines, instabilité (80 changements de désigné). |
| Mesure et validation | **A−** | Très bonne instrumentation ; manque l'hétérogénéité des équipes et des mesures par possession. |

**Une refonte complète n'est pas justifiée.** Deux sous-systèmes seulement sont à remplacer par un modèle différent (la valeur des lieux du porteur, le déclenchement de la défense) ; tout le reste se garde.

---

## PARTIE 2 : CARTOGRAPHIE TECHNIQUE

Tout le code utile est dans `jeu/src/` (166 fichiers C#, environ 47 000 lignes avec les tests ; le moteur de match proprement dit, `Match.Agents*`, fait 14 475 lignes).

### La boucle (un pas = 0,1 s)

`MoteurAgents.JouerLeMatch` (`Match.Agents/MoteurAgents.cs`), pour chaque pas : (1) photo figée de l'état (`etat.Photographier`) ; (2) **préparation de la Décision** : phase (R18), désignations des défenseurs (R75), cibles de tous les joueurs (R21 à R29, R77 à R79, R97 à R101, R103, R107), lectures d'anticipation (R104) ; (3) chaque joueur décide sur la même photo (`Decider`) : un déplacement visé + un geste éventuel ; (4) la **Physique** applique les intentions (`PhysiqueDuPas.Appliquer`) : mouvements, contrôle, passes, tirs, duels, ballon, hors-jeu, ballon mort. Aucune horloge ni aléa hors des trois flux de graine (`decision`, `physique`, `arbitre`).

### Les systèmes

| Système | Rôle | Entrées | Sorties | Fonctions principales |
|---|---|---|---|---|
| **Boucle** `MoteurAgents` | Cadence, périodes, journal | Entrée du match, réglages | Lignes de journal | `JouerLeMatch`, `PoserPourLeCoupDEnvoi` |
| **Photo** `PhotoDeLInstant`, `EtatDuMatch` | État figé lu par tous | État du pas précédent | Joueurs, ballon, frappe en cours, désignations | `Photographier` |
| **Placement** `DecisionDesJoueurs.Cibles`, `Placement` | Où se tient chaque joueur sans geste | Photo, tactique (40 photos de formation, consignes de bloc) | Cible, allure, motif par joueur | `PositionsDePhoto`, `DecalerLeBloc`, `Compacter`, `Ecarter`, `SeDemarquer`, `Aligner` |
| **Décision du porteur** `LePorteurDecide.cs`, `NotesDuPorteur.cs` | Choisir un geste | Photo, scène (partenaires vus, adversaires, pression) | Geste PASSER / TIRER / CONDUIRE / DRIBBLER / TEMPORISER / DEGAGER / CENTRER | `GesteDuPorteur`, `Evaluer`, `Choisir`, `TirDeRepli` |
| **Ligne de passe** `LaLigneDePasse.cs` | Fermeture d'une passe par chaque adversaire (au temps) | Trajectoire prévue, réaction et course des adversaires | Valeur `f` de 0 à 1, rencontre `W` | `Prevoir`, `Fermeture` |
| **Défenseur désigné** `LeDefenseurDesigne.cs`, `SortirSurLePorteur.cs`, `CompenserUnPartenaireDepasse.cs` | Un défenseur sort sur le porteur | Photo, porteur | Désignation (cadrer / couper / presser) + cible | `Designer`, `DesignationDeR115`, `Noter`, `CibleDeLOption` |
| **Marquage, couverture, ligne** `LaLigneLeMarquageLaCouverture.cs` | Corrections partielles de position | Cibles de placement, adversaires | Cibles corrigées | `Aligner`, `Marquer` (k = 0,3), `Couvrir` (0,5) |
| **Protéger l'axe** `ProtegerLAxe.cs` | Zone de danger à 25 m du but | Position du ballon | Preneurs, couvreur, fermeurs | `Zone`, `Prendre`, `CouvrirSurLaLigne`, `FermerLAxe` |
| **Anticiper** `AnticiperUnePasse.cs` | Un défenseur part sur une passe lue | Notes du porteur brouillées | Marque d'anticipation (48 par match) | `LireLesPasses` |
| **Tacler, dribbler** `TaclerEtDribbler.cs` | Geste TACLER du désigné ; option DRIBBLE | Photo | Gestes | `TacleSelonR80`, `CouvertOuDernier`, `AdversaireADribbler` |
| **Fermeture des lignes** `FermerLesLignes.cs` (R116-R118), **Sortir ou tenir** `SortirOuTenir.cs` (R119-R125) | Défense avancée, **éteints par défaut** | Photo | Cibles | voir partie 3 |
| **Physique du pas** `PhysiqueDuPas`, `LeBallonJoue`, `CourseAuBallon`, `PhysiquePas`, `LeControle` | Mouvement, passes, contrôle, interceptions | Intentions | Événements | `Appliquer`, `JouerLeBallonLibre`, R57 (course au ballon) |
| **Tir et gardien** `TirEtGardien.cs` | Trajectoire, contre, arrêt | Geste TIRER | But / arrêt / contre | `Tirer`, R69 |
| **Duels** `DuelsAuSol.cs`, `JeuDeTete.cs`, `ChanceDuDuelAuSol.cs` | Tacle, dribble, faute, duel aérien | Gestes, positions | Éliminations, fautes, têtes | `ChanceDeFaute`, `CommettreLaFaute`, R85 |
| **Mesure** `Mesures/`, `Lot/` | Bilans en lot | Journaux | Tableaux | commande `./simu lot` |

### Paramètres tactiques réellement lus (R88)

Lus : `bloc.hauteur`, `bloc.hauteur_ligne`, `bloc.compacite`, `bloc.agressivite_tacles`, `progression.largeur`, `dernier_tiers.tirs_de_loin`, `relance.type`, et les curseurs `rayon_liberte`, `rigueur_replacement`, `risque_passe`, `longueur_passe`, `tir`, `centre`, `conduite`, `dribble`, `effort_pressing` (rôle défense), `serrage_marquage`, `agressivite_duel`. **Non lus** (confirmé dans l'en-tête du journal) : `tempo`, `cote_prefere`, `recherche`, `centres`, `patience`, `piege_hors_jeu`, `transition_offensive`, `transition_defensive`, `soutien`, `entre_les_lignes`, `entree_surface`, `decrochage_profondeur`, `interieur_largeur`, et tous les curseurs de rôle d'attaque dans les rôles de défense. Le code dit que c'est prévu pour l'étape 4 ; c'est important pour l'axe 5 (aucun état de transition n'existe dans le moteur).

### Ce qui est implémenté, activé, désactivé, exécuté

| Mécanisme | Implémenté | Activé par défaut | Exécuté dans le match 42 |
|---|---|---|---|
| Désignation R75/R115, tacle R80, dribble R47 | oui | oui | oui (4 dribbles, 19 tacles) |
| Protection de l'axe R97-R101, retouche du 14 | oui | oui | oui (fermeture d'axe 0,4 % des pas) |
| Anticipation R104 | oui | oui | 48 fois |
| Jeu de tête R85, R108-R112 | oui | oui | 68 têtes, 7 duels |
| Tir de repli R113 | oui | oui | 35 tirs de repli |
| **Retouche du va-et-vient (R115 tour 2)** | oui | **non** | non |
| **Fermeture des lignes R116-R118** | oui | **non** | non |
| **Sortir ou tenir R119-R125** | oui | **non** | non |
| Transitions, tempo, patience, centres tactiques | non (étape 4) | — | — |

---

## PARTIE 3 : AUDIT DÉTAILLÉ DES SIX AXES

### Les chaînes d'exécution tracées

**Chaîne T (un tir après réception)**
1. Pas t : le passeur frappe (PASSER). Le ballon vole en moyenne 0,88 s ; état « libre ».
2. Pendant le vol : `Designer` → `PorteurPourLaDefense` rend rien (le ballon n'est ni « tenu », ni un contrôle raté) → **plus de désignation** (`LeDefenseurDesigne.cs`). Seuls peuvent bouger : le placement (formation selon la zone du ballon), R57 (un défenseur par passe au sol, `chasse.k_interception = 1`), R104 (anticipation, 48 par match).
3. Réception (`LeControle`) ; `controle.delai = 2` : au pas 1 le porteur rend TEMPORISER, au pas 2 sa **première décision** (`GesteDuPorteur`, `attente < ControleDelai`).
4. `Preparer` → `Designer` cas (a) : un défenseur est désigné au même pas : il part de là où il était, au pas 2.
5. `Evaluer` : passes au sol vers les partenaires vus, passes lobées, tir (si ≤ 35 m), centre (rare), 3 conduites, dribble, dégagement, temporisation. Note = V(lieu) × p − w × (1 − p) × Vadv(lieu) + bonus ; pour le tir, `TirValeur × p − TirCoutEchec × (1 − p) + bonus`.
6. `TirDeRepli` (R113) peut forcer le tir si les 4 conditions sont vraies.
7. `Choisir` : plus haute note. 78 des 111 tirs du match 42 partent dans les 0,7 premières secondes de possession (la plupart à la toute première décision) ; 111 sur 111 dans les 10 s après une réception.
8. Physique `Tirer` : cible = coin éloigné du gardien à 1 m du poteau, erreur σ = 4° × E, vitesse 18 à 28 m/s, contre possible (rayon 0,5 m), arrêt R69.

**Chaîne D (défense sur le porteur)** : porteur tenu → `Designer` (a/b/c/e/d) → `DesignationDeR115` (premier à pouvoir arriver au point de cadrage, dans `defense.rayon_sortie` = 8 m, 12 m au curseur maximal) → `Noter` (cadrer / couper / presser) → `CiblerLesDefenseursDesignes` (cible à chaque pas, allure 1) → `CouvertOuDernier` → `TacleSelonR80` si ≤ 1,5 m.

**Chaîne P (passe)** : `PartenairesVus` (2 + 8 × vision partenaires, dans 15 + 50 × vision m) → `PointDeLaPasse` → `LaLigneDePasse.Prevoir` / `Fermeture` (temps de réaction et course de chaque adversaire contre le temps du ballon) → `p = 0,95 − 0,006 d − 0,5 f − 0,2 (pression + pression du receveur) + technique` → note → choix → Physique.

### Faits mesurés sur le match de graine 42 (utilisés plus bas)

- Tirs : 111 ; distance médiane au but 13,6 m ; défenseur de champ le plus proche à 4,0 m (médiane) ; 4 défenseurs plus près du but que le tireur dans 76 cas sur 111, mais hors du cône tireur-poteaux (100 tirs sur 111 sans défenseur dans le cône).
- Passes reçues dans les 25 m du but adverse : **235 sur 1 161 (20 %)** ; 113 d'entre elles (48 %) sont suivies d'un tir dans les 4 s. 5,6 passes par possession avant un tir (médiane).
- Pression du porteur à la première décision : 63 % des cas à zéro ; adversaire le plus proche, médiane 4,3 m (15 % sous 2 m).
- Motifs des défenseurs quand l'adversaire a le ballon : marquage 35 %, placement 35 %, couverture 7 %, **cadrage 6,4 %**, alignement 6,3 %, coupe de ligne 0,6 %, **fermeture d'axe 0,4 %**, anticipation 0,0 %, pressing 0,0 %.
- Désignation : changements de désigné pour un même porteur 679 (cas (e) 425, période 245, désigné qui ne peut plus 9) ; 15,7 % des pas de cadrage avec un cadreur dépassé ; 81 allers-retours.
- Passes : 63 % vers l'avant (plus de 3 m), 30 % latérales, 7 % vers l'arrière ; gain moyen 6,3 m ; longueur médiane 12,9 m (90e centile 26,6 m) ; 9 changements d'aile de plus de 25 m ; 1 seul centre approximatif.
- Décisions : 3 942 ; conduite 56 %, passe au sol 33 %, tir 2,8 %, temporisation 3,7 %, dégagement 1,9 %, passe lobée 2,4 %, **dribble 4 (0,1 %)**. Le dribble est évalué 250 fois ; le centre 20 fois.
- Fautes : 2 ; duels au sol 23 (dont 19 tacles) ; têtes 68, dont 61 sans duel.

### Essais de confirmation (copie dans `/tmp`, 20 graines chacun, graines 1 à 20)

| Essai (changement dans la copie) | Buts | Tirs | Cadrés | Contrés | Passes | Interceptées | Fautes | Duels sol | Duels aériens |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| **Base, tel que livré** | 33,2 | 112 | 64 | 31 | 1 421 | 173 | 3,1 | 34 | 7 |
| **Presser le receveur dès la frappe** (6 lignes dans `PorteurPourLaDefense`) | **18,4** | **61** | 34 | 18 | 1 696 | 250 | 5,2 | 59 | 11 |
| Gardien : plongeon 5 m par seconde de vol (4 avant) | 26,9 | 111 | 64 | 29 | 1 397 | 173 | 3,0 | 33 | 7 |
| Gardien : plongeon 6 | 19,4 | 106 | 59 | 30 | 1 380 | 174 | 3,0 | 33 | 6 |
| Gardien : plongeon 8 | 10,8 | 108 | 62 | 30 | 1 374 | 176 | 3,3 | 34 | 8 |
| Gardien : plongeon 8 et portée 2,0 | **1,8** | 108 | 60 | 33 | 1 359 | 175 | 2,6 | 31 | 8 |
| Gardien : réaction 0,2 (0,35 avant) | 18,9 | 107 | 59 | 30 | 1 379 | 170 | 3,1 | 35 | 6 |
| Point visé à 2 m du poteau (1 m avant) | 27,9 | 113 | **80** | 27 | 1 408 | 175 | 3,2 | 36 | 8 |
| Délai de contrôle 10 pas (2 avant) | 32,6 | 102 | 52 | **63** | 1 156 | 112 | 7,5 | 68 | 9 |
| Valeur d'un tir 0,3 (1,0 avant) | 20,9 | 70 | 40 | 22 | 1 422 | 183 | 4,6 | 54 | 5 |
| Marquage 0,9 (0,3 avant) | 25,1 | 97 | 53 | 30 | 1 444 | 183 | 4,2 | 49 | 7 |
| Rayon du duel aérien 4 m (1,5 avant) | 33,6 | 107 | 62 | 28 | 1 401 | 162 | 3,0 | 33 | **43** |
| Fermeture des lignes allumée (R116-R118) | 26,8 | 91 | 51 | 26 | 1 425 | **268** | 3,3 | 34 | 6 |
| **Sortir ou tenir allumé (R119-R125)** | **39,7** | **139** | 79 | 37 | 1 442 | 158 | 2,5 | 28 | 6 |
| Les trois lots + retouche du va-et-vient | 37,4 | 135 | 77 | 39 | 1 428 | 220 | 2,3 | 27 | 5 |

Le patch de l'essai 2 (six lignes ajoutées dans `PorteurPourLaDefense`, copie seulement) : si le ballon est libre et que la frappe en cours est une passe de l'équipe en possession vers un partenaire connu, ce partenaire est traité comme le porteur pour la défense.

Lecture honnête de ces essais : ils **prouvent des mécanismes**, pas des valeurs à retenir. En particulier, ramener le nombre de buts à 2,7 en réglant le gardien serait exactement le geste interdit (régler un chiffre). Et l'essai « presser dès la frappe » fait remonter les passes (1 696) : retirer le temps mort de la défense rend le jeu plus disputé et plus haché, ce qui n'est pas un défaut à corriger ici mais montre que la circulation devra être revue ensuite.

---

### AXE 1 : PRISE DE DÉCISION OFFENSIVE

**Fonctionnement actuel.** `GesteDuPorteur` décide à `controle.delai` (2 pas) puis tous les `decision.periode` (5 pas). `Evaluer` note chaque option avec une même formule : `note = V(D) × p − w × (1 − p) × Vadv(E) + bonus`, V étant `valeur.max (0,3) × (1 − d/100)²` (d = distance au centre du but adverse, plancher 0,005). `Choisir` prend le maximum, à égalité la première option dans l'ordre fixe de R32. Bruit de ±0,01 × (1 − qualité de décision) et ±0,02 × pression × (1 − sang-froid) (R48). Les caractéristiques individuelles agissent par `vision` (nombre et portée des partenaires vus), `qualite_decision` et `sang_froid` (bruit), `passe`, `tir`, `dribble` (écarts de réussite estimée) ; les curseurs tactiques ajoutent des bonus de 0,01 à 0,05.

**Pourquoi tirent-ils si souvent après une réception ?** Quatre causes empilées.

1. **Le tir est évalué à la toute première décision (pas 2), alors que personne n'a eu le temps de réagir** (chaîne T). *Confirmé* : 78 tirs sur 111 dans les 0,7 premières secondes de possession ; l'essai « délai de contrôle 10 pas » fait doubler les tirs contrés (63) et les duels (68).
2. **La valeur de l'option tir est d'une autre échelle que celle des lieux.** Un tir réussi vaut 1,0 (`tir.valeur`), alors que le meilleur lieu du terrain vaut 0,3 (`valeur.max`). À 13 m du but, un tir estimé à p = 0,30 a une note d'environ 0,26 ; garder le ballon à ce même endroit vaut 0,25 × 0,95. Dès que p dépasse 0,25, le tir gagne toutes les autres options, et il le fait **sans que la note du tir sache ce qu'il y a devant** au-delà du cône (`tir.perte_cone`, 0,2 max) et de la pression (0,2 max). *Confirmé* (notes du porteur, match 42 : par exemple tir 0,263 contre conduite 0,234 à 14 m, pression nulle).
3. **L'estimation du tir n'est pas indépendante de la physique.** Le porteur estime p ≈ 0,30 à 13 m ; le moteur marque effectivement 30 % de ses tirs. L'estimation est donc *juste dans ce moteur* et le choix de tirer est « rationnel » : le défaut est dans le dénouement physique (axe 4, cause C-D) et dans l'absence de défense devant le tireur, pas dans l'arithmétique du porteur. Corriger la note sans corriger le dénouement ferait tirer moins sans rendre le tir plus réaliste. *Probable* (cohérence mesurée ; essai complémentaire utile : mesurer la réussite réelle par distance et angle sur 1 000 matchs et la comparer à `p`).
4. **R113 force le tir quand il n'y a plus d'option** (pression exactement nulle, conduite fermée, personne à servir devant, `p0 > 0,05`). 35 tirs sur 111 (31 %) sont des tirs de repli. Le code l'assume comme rustine : « la carte de valeur provisoire ne lit que la distance au but ; garder le ballon à 20 m y vaut trois fois un tir [...] R113 est une règle locale qui tombera le jour où la carte lira la défense ». *Confirmé*.

**Hiérarchisation et avantages artificiels.** Il n'y a pas de hiérarchie explicite entre options (le maximum de notes décide), mais trois avantages structurels :
- La **conduite vers le but** (56 % des décisions) est une option sans risque propre : `p = 1 − 0,6 × fermeture − 0,3 × pression`, avec `fermeture` mesurée à la distance au segment (4 m d'espace libre). Un adversaire à 2 m sur le trajet donne p = 0,7, que le dribble (p = 0,45) ne bat presque jamais. *Confirmé* : dribble évalué 250 fois, choisi 4 fois (note 0,065 contre 0,129 pour la meilleure passe dans l'exemple lu).
- La **temporisation** n'a aucune valeur propre (V du lieu courant × p, moins une usure) : elle ne bat jamais une option qui monte.
- Le **centre** n'est évalué que si |v| ≥ 20 m et u ≥ 80 m, et n'a jamais de valeur propre : sa note est `V(zone à 9 m) × p` avec p ≈ 0,3 à 0,4, donc ≈ 0,09 contre 0,155 pour la conduite voisine. Évalué 20 fois dans le match, choisi 0 fois (les 20 évaluations donnent conduite 12, passe 3). *Confirmé*.

**Contexte collectif.** Il n'y en a pas dans la décision du porteur : ni score, ni temps, ni tempo, ni schéma de jeu, ni position des coéquipiers autre que « partenaire vu ». Les curseurs tactiques « tempo », « patience », « centres » sont **non lus**. Le porteur ne sait pas qu'un coéquipier peut se démarquer dans deux secondes ; il évalue uniquement l'état instantané.

**Conséquence footballistique.** Le porteur agit comme un algorithme de descente de gradient : il monte au but jusqu'à ce qu'un tir ait une note maximale, et il tire à la première occasion.

### AXE 2 : ORGANISATION DÉFENSIVE COLLECTIVE

**Fonctionnement actuel** (voir chaînes). Position de base = **table de 40 photos** (4 hauteurs × 5 couloirs du ballon × possession), décalée par `bloc.hauteur`, `hauteur_ligne`, `compacite` (R23, R24). Puis, dans l'ordre de R29 : alignement de la ligne sur son meneur (R77), marquage (R78 : chaque joueur fait 30 % du chemin vers le point de marquage de l'adversaire le plus proche de sa cible, à 8 m au plus, côté but), couverture (R79 : un partenaire fait 50 % du chemin vers la place quittée par le désigné), et **un seul défenseur désigné** (R75/R115) qui va cadrer (point à 2 m du porteur sur la ligne vers son but), couper une ligne ou presser. À moins de 25 m du but (R97-R101), des preneurs, un couvreur et deux fermeurs se placent. Tout est recalculé à chaque pas, sans mémoire.

**Est-il vraiment collectif ?** Non, au sens de coordonnées partagées : c'est *un acteur réactif plus une formation statique*. Les autres joueurs ne réagissent ni à la trajectoire d'une passe en vol, ni à la menace du receveur, ni aux courses sans ballon. Sur les 15 510 pas où un joueur tient le ballon, 87 % ont un désigné, mais **0 défenseur dans le cône de tir 90 % du temps** et seulement 0,10 fermeur de l'axe par tir.

**Pourquoi la désignation change-t-elle autant ?** Mécanisme *probable* : chaque nouveau porteur (une passe toutes les 1,1 s environ) relance une désignation (cas (b)) ; en plus, la période (cas (d), toutes les 5 pas, 245 fois) et le cas (e) relu (425 fois, quand le désigné est « dépassé » de plus de `compensation.marge` = 1 m) remettent le choix en jeu à chaque fois que le classement des temps d'accès bascule. Le critère de choix est le *temps d'accès instantané au point de cadrage* d'un porteur qui se déplace : à égalité approximative entre deux défenseurs, le moindre mouvement du porteur permute leurs rangs (81 allers-retours rangés en 3 causes : porteur 46, course 35, cible 0). *Hypothèse à confirmer* : mesurer la distribution des écarts de temps d'accès entre le premier et le deuxième candidat au moment d'un changement (si 80 % sont sous 0,2 s, c'est un problème de seuil d'hystérésis).

**Pourquoi 15,7 % de cadreurs dépassés ?** *Hypothèse* : la cible de cadrage est à 2 m du porteur sur la ligne vers son but ; le porteur *conduit vers le but à 80 % de sa vitesse maximale* (`conduite.part_vitesse`) et le défenseur reçoit une cible mouvante qui recule à vitesse maximale avec une accélération limitée. À confirmer en comparant vitesses et accélérations au pas du dépassement dans le journal (positions et motifs sont disponibles par pas).

**Menaces sans ballon, courses dans le dos.** Il n'existe **aucune** représentation d'une menace sans ballon en dehors de la zone de danger : le marquage (R78) est un déplacement partiel vers l'adversaire le plus proche de la cible de placement du défenseur, pas une évaluation de qui est dangereux ; deux joueurs peuvent marquer le même adversaire (« rien ne les répartit avant l'étape 4 », docstring de R78). En zone de danger, les preneurs (R101) fixent un attaquant chacun, ce qui est la seule vraie notion de responsabilité individuelle. Les courses dans le dos ne sont pas lues : un attaquant se déplace d'au plus `rayon_liberte` (≤ 8 m) autour de sa position de photo (`SeDemarquer`), donc il n'y en a presque pas à défendre (axe 5).

**Contradictions repérées entre responsabilité individuelle et position collective.**
- Le désigné **quitte** la ligne pour cadrer ; R79 (couverture partielle de 50 %) compense seulement à moitié, R106/R107/R115 corrigent ensuite ce que cette compensation partielle a cassé (cas (e), relais, retour de ligne : 12 342 joueurs-pas de retour de ligne par match).
- R102 « retarder » : tant qu'il est couvert, le désigné **ne tacle pas** ; mais il n'a pas non plus de comportement de pression plus intense (le motif « pressing » vaut 0,0 % des pas).
- `Preneur` (R101) fait 30 à 65 % du chemin vers le point de marquage, jamais le contact (kz = k + g × 0,5 × (1 − k), g ≤ 1), donc un attaquant marqué « de près » reste à plusieurs mètres.
- La fermeture des lignes (R116-R118) allumée fait monter les interceptions de 173 à 268 et baisser les tirs de 112 à 91 : **elle va dans le bon sens**. « Sortir ou tenir » (R119-R125) allumé fait **monter** les tirs (139) et les buts (39,7) : il aggrave. À ne pas allumer en l'état.

### AXE 3 : POSSESSION, PASSES ET PRESSION

**Fonctionnement actuel.** Le porteur voit `2 + 8 × vision` partenaires (6 à vision 50) dans un rayon de `15 + 50 × vision` m (40 m). Pour chacun : point visé D = position + vitesse × durée estimée, hors-jeu écarté, `p` de la formule ci-dessus, lecture de la ligne **au temps** (2.2f : réaction + course de chaque adversaire contre le temps du ballon, marge 0,3 s), terme de réception (la pression que le receveur subira). Bonus de longueur ±0,02 (curseur et consigne). Passes lobées si d ≥ 20 m.

**Pourquoi tant de passes sans opposition significative ?**
1. **Le porteur lâche le ballon dès qu'il peut** : 642 des 1 304 passes au sol sont décidées dans les 5 premiers pas de possession (0,5 s).
2. **Pas de pression avant la réception** (chaîne T) : à la première décision, 63 % des porteurs sont à pression nulle et 15 % seulement ont un adversaire à moins de 2 m.
3. **La lecture de ligne est bonne mais reste unique** : `chasse.k_interception = 1` (R57 : un seul défenseur est envoyé couper une passe au sol) et R104 (48 anticipations par match) ; la valeur de 12 % d'interceptions et de 4 % de passes contrées est dans l'ordre du réel pour le taux de réussite, mais sur des passes qui restent à 12 m en moyenne vers un partenaire libre.
4. **Aucun coût de la possession** : la note d'une passe ne contient ni la fatigue, ni le risque de perte à long terme, ni la possibilité de relancer. Une passe vers l'arrière vaut V(D) plus petit : elle n'est choisie que si la pression fait chuter p de façon marquée (7 % des passes).
5. **Les partenaires sont placés par la photo + démarquage local** : leurs positions ne dépendent pas de la décision du porteur ; ils ne s'ouvrent pas pour une passe annoncée (pas de lecture de la même intention de leur côté, sauf « le receveur vise vient au ballon » en 2.2h).

**Progression territoriale.** Gain moyen 6,3 m par passe, 20 % des passes reçues dans les 25 m du but, aucune passe de 40 m ou plus en quantité (90e centile 26,6 m). Les passes diagonales longues et changements d'aile sont quasi absents (9 de plus de 25 m). Cause : même gradient que l'axe 1, plus l'absence de valeur des « espaces » côté faible (la carte est en distance au but, symétrique).

**Interactions de pression et compacité.** Le bilan observe que `compacite 1` et `5` donnent presque le même nombre de passes entre les lignes, dans le mauvais sens. *Hypothèse* : la compacité (R24) modifie la longueur du bloc sans changer qui défend le porteur, donc ne change pas la pression ; elle ne change que la place des partenaires à lire. Expérience nécessaire : compter les passes interceptées par couloir et par ligne sous `compacite` 1 et 5 sur 200 graines.

### AXE 4 : DUELS ET INTERACTIONS PHYSIQUES

**Fonctionnement actuel.**
- **Tacle** : seul le désigné tacle (`TacleSelonR80`), seulement à ≤ 1,5 m du porteur, hors délai de 1 s après un duel, si la chance estimée dépasse 0,5 − 0,2 × agressivité, et seulement s'il est « couvert ou dernier » (R102), sinon il « retarde » sans geste.
- **Faute** : tirée par l'arbitre uniquement quand un duel contient un tacle (`DuelsAuSol.cs`, R82 : `faute.base 0,1`, plafond 0,6). Aucun autre déclencheur de faute dans le code (recherche de « faute » : une seule définition, `CommettreLaFaute`).
- **Duel aérien** : deux joueurs de camps différents à ≤ 1,5 m du chemin du ballon à hauteur de tête (R85) ; sinon tête sans duel (R109).
- **Protection de balle, perte sous pression** : pas de geste de protection ; la pression ne fait qu'augmenter l'erreur d'exécution (`execution.part_pression`) et la probabilité de contrôle raté.

**Pourquoi si peu de confrontations ?**
1. **Un seul défenseur peut engager un duel au sol** (le désigné, et seulement à 1,5 m) : 19 tacles par match, 2 fautes.
2. **Les fautes n'ont qu'une source** : le tacle. Pas de poussée, de maillot, de faute sur le dribble ou sur une course sans ballon, pas de faute aérienne. *Confirmé* : l'essai à délai de contrôle 10 pas (plus de duels : 68) fait monter les fautes à 7,5, mais reste loin de 12 par équipe.
3. **Pas de pénalty** : une faute dans la surface est ramenée sur la ligne (`CommettreLaFaute`). Dans un moteur où les tirs partent de 13 m, c'est un déficit de contact pour le défenseur (aucune sanction dans la surface). *Confirmé* (docstring de `DuelsAuSol.cs`).
4. **Les duels aériens sont rares parce que la contestation est rare** : la course au ballon n'envoie qu'un joueur par équipe (R57), et le rayon de 1,5 m est étroit. L'essai à 4 m donne 43 duels au lieu de 7. *Confirmé* (mécanisme) ; la valeur réaliste est à établir par la Recherche.
5. **Les têtes sans duel (88-90 %)** sont une conséquence directe : peu de joueurs adverses autour du point de chute. Têtes : 54 par match, principalement dégagements (76 dégagements au total) et passes lobées (95).

**Cohérence distances et déclenchements.** Elle est cohérente *dans* le modèle (rayon de tacle 1,5 m, de duel aérien 1,5 m, de contre 0,5 m), mais **ces seuils sont les mêmes pour tous les joueurs et indépendants de la vitesse relative** ; un défenseur qui court à 7 m/s traverse un rayon de 1,5 m en 0,2 s, soit 2 pas : la fenêtre de déclenchement est trop courte pour être atteinte à coup sûr à la fréquence de décision (`defense.periode` 5 pas pour la désignation, mais le tacle est testé à chaque pas : correct).

### AXE 5 : VARIÉTÉ DES SITUATIONS DE JEU

| Comportement | Verdict | Cause |
|---|---|---|
| **Centres** | Implémenté, **évalué 20 fois par match, jamais choisi** (condition trop étroite et note dominée) | Condition |v| ≥ 20 m et u ≥ 80 m ; V du lieu de réception 0,25 × p 0,3-0,4 ; la conduite « vers le but » (angle 0 ou ±45° par rapport au but) ramène les ailiers vers l'axe : aucune conduite le long de la ligne. Consigne tactique `dernier_tiers.centres` non lue. |
| **Débordements** | **Non implémenté** | Pas d'option « conduire vers la ligne de touche/de fond » ; pas de course d'un latéral ; `SeDemarquer` borné à `rayon_liberte` autour de la position de photo. |
| **Dribbles / un contre un** | Implémenté, **dominé** | Voir axe 1 : p = 0,45 contre conduite 0,7 et passes 0,7-0,8. Évalué 250 fois sur 3 831 décisions (adversaire à moins de 2,0 m et devant), il perd presque toujours. J'avais soupçonné que le cadrage à 2,0 m tombait pile sur le seuil du dribble (2,0) ; l'histogramme ne le confirme pas (plat de 1,75 à 4 m, 15 % des décisions sous 2 m) : **hypothèse écartée**. |
| **Contre-attaques / transitions** | **Non implémenté** | `transition_offensive` et `transition_defensive` sont déclarés « non lus » (étape 4) ; la phase du jeu se réduit à « relance » / « attaque placée » selon la distance à son but (R18). Aucun état « perte récente », aucune course immédiate. |
| **Appels en profondeur, courses dans la surface** | **Non implémentés** | Pas d'intention de course sans ballon ; la limite du hors-jeu *rabat* même les joueurs (R26 : recul à `limite − marge`). |
| **Passes longues** | Implémenté, **rare** | Passe lobée si d ≥ 20 m ; son p (0,8 − 0,005 d) la fait perdre contre une passe au sol à 12 m (0,95 − 0,006 d, moins pression) : 95 lobées sur 1 400 passes (7 %), dont une partie de dégagements. Le bonus de longueur (±0,02) est 10 fois plus petit que l'écart de V. |
| **Seconds ballons** | Partiellement émergent | Le ballon libre déclenche R57 (un joueur par équipe) ; pas de comportement de regroupement autour d'un duel aérien. |

**Absent parce que...** : *non implémenté* (débordements, transitions, appels, seconds ballons), *trop restrictif* (centres), *dominé par d'autres comportements* (dribbles, passes longues).

### AXE 6 : ARCHITECTURE GÉNÉRALE ET INTERACTIONS

Questions de la mission, une par une.

1. **Le déplacement influence-t-il artificiellement la défense ?** Oui, par la *décision de cibles à vitesse maximale pour tous* : le désigné reçoit « allure 1 » en permanence (R76) et se heurte à l'accélération limitée (`deplacement.acceleration_plancher 2 + 4 × attribut/100 = 4 m/s²`). *Probable*.
2. **Le tir intervient-il avant la réaction des défenseurs ?** **Oui, confirmé** : chaîne T. 78 tirs sur 111 partent à 0,2 s de possession ; le défenseur désigné n'existe que depuis ce même pas. C'est le résultat architectural n° 1.
3. **Le système de passe ignore-t-il des pressions créées par la défense ?** Il en ignore deux : (a) la pression future d'un défenseur déjà lancé (seule R104 en tient compte, 48 fois par match) ; (b) le désigné en route vers le receveur (le terme de réception de la note n'est qu'une distance instantanée dans `pression.rayon` = 4 m). *Confirmé* (code).
4. **Responsabilités défensives en conflit avec le positionnement collectif ?** Oui, voir axe 2 : le désigné quitte sa place, R79 couvre à 50 %, R106/R107/R115 corrigent. Chaque règle ajoutée a sa propre allure, son propre motif, son interrupteur.
5. **Trop dépendants de règles locales ?** Oui. Le moteur contient 125 règles numérotées en dix jours de développement, dont une vingtaine de rustines nommées (« retouche du 14 », « tour 5 de R106 », « tour 2 de la retouche du va-et-vient »). Chacune a été validée contre sa propre fiche, mais aucune ne s'appuie sur un état du monde commun (« où est le danger ? », « qui contrôle quelle menace ? »).
6. **Priorités excessives.** R113 passe devant la note (exception à R49) ; R102 interdit le tacle quand il est « couvert » (priorité à la sécurité) ; R98 force le cadrage intérieur en zone de danger. Aucune n'est mesurée contre une autre.
7. **Boucles de rétroaction ou oscillations.** Oui : allers-retours de désignation (81 par match), joueurs-pas de retour de ligne (12 342), cadreurs dépassés (15,7 %). *Probable* : même cause (classement instantané des temps d'accès sans hystérésis).
8. **Informations cohérentes au même instant ?** Oui sur la forme : **une photo par pas pour tous** (point fort de l'architecture). Le défaut est d'un autre ordre : la photo est celle de la *fin du pas précédent*, donc tous les joueurs ont 0,1 s de retard, et la Décision calcule d'abord les désignations puis les cibles puis éventuellement les lectures d'anticipation et *refait* les cibles (`Preparer`, deux appels à `Cibles`) : coûteux mais cohérent.

**Un même défaut architectural qui explique plusieurs anomalies** (partie 4, groupes G1 à G4) : l'asynchronie défense/attaque (tirs, passes, pression, duels, cadreurs dépassés) ; l'absence de modèle de danger partagé (axe, centres, ailes, dribbles, tirs de repli, marquage partiel).

---

## PARTIE 4 : MATRICE DES PROBLÈMES

Gravité de 1 (mineur) à 5 (bloquant pour le réalisme). Certitude : **C** confirmé, **P** probable, **H** hypothèse. Priorité : 1 (d'abord) à 5.

| # | Problème | Cause | Fichier / fonction | Gravité | Certitude | Priorité |
|---|---|---|---|---:|---|---:|
| 1 | Aucun pressing avant la réception ; tir à 0,2 s | Désignation seulement si ballon tenu ; première décision à `controle.delai` = 2 | `LeDefenseurDesigne.PorteurPourLaDefense`, `Designer` ; `LePorteurDecide.GesteDuPorteur` | 5 | **C** (code + essai : 112→61 tirs) | 1 |
| 2 | 30 % de buts par tir (51 % par cadré) | Tir visé au coin éloigné à 1 m du poteau, σ = 4° ; gardien provisoire à portée 2,1 m | `TirEtGardien.cs` (`Tirer`, R69), réglages `gardien_provisoire.*`, `tir.marge_poteau` | 5 | **C** (essais : 33→1,8 buts) | 1 |
| 3 | Carte de valeur aveugle à la défense ; progression verticale, tir au premier signe | `ValeurDuLieu` = f(distance au but) ; `TirValeur` 1,0 contre `ValeurMax` 0,3 | `LePorteurDecide.cs` : `ValeurDuLieu`, `Note`, `Evaluer` | 5 | **C** | 2 |
| 4 | Défense « un acteur + formation » ; cône ouvert à 90 % | Photos + marquage 30 % + couverture 50 % + un désigné | `Designer`, `Marquer`, `Couvrir`, `Cibles` | 4 | **C** | 2 |
| 5 | 1,6 faute par équipe, 7 duels aériens | Faute seulement sur tacle ; un seul tacleur ; rayon aérien 1,5 m ; un seul chasseur de balle | `DuelsAuSol.cs`, `TacleSelonR80`, `JeuDeTete.cs`, R57 | 4 | **C** | 3 |
| 6 | 1 405 passes, 85 % de réussite, aucune circulation arrière | Décision à 0,2 s ; pas de valeur de conservation ; gain moyen 6,3 m | `Evaluer`, `BonusDeLongueur`, `GesteDuPorteur` | 3 | **P** | 3 |
| 7 | Désigné qui change 679 fois, 15,7 % de cadreurs dépassés, 81 allers-retours | Classement instantané des temps d'accès sans hystérésis ; cible de cadrage qui recule en vitesse maximale | `DesignationDeR115`, `CasERelu`, `RelaisDeR115` | 3 | **P / H** | 3 |
| 8 | Centres jamais joués | Conditions étroites, valeur faible, conduite sans option de ligne de fond | `Evaluer` (R43), `ConduiteBut/Droite/Gauche` | 3 | **C** | 4 |
| 9 | Dribbles : 4 par match | p = 0,45 dominé par la conduite et la passe ; peu d'adversaires à moins de 2 m devant | `AdversaireADribbler`, `Evaluer` (R47) | 3 | **C** | 4 |
| 10 | Pas de transitions, appels en profondeur, débordements | Non implémentés (étape 4) ; démarquage local ≤ 8 m | `Placement.SeDemarquer`, `LectureDesTactiques` | 3 | **C** | 4 |
| 11 | 50/50 de possession, aucune domination | Équipes toutes à 50 partout, même tactique | `donnees/equipes/*.json`, `donnees/scenarios/*.json` | 2 | **C** (donnée) | 2 (mesure) |
| 12 | Tirs de repli (31 % des tirs) | R113 force le tir quand les 4 conditions sont vraies, exception à R49 | `TirerDeLoin.cs`, `TirDeRepli` | 2 | **C** | 5 (tombera avec 3) |
| 13 | « Sortir ou tenir » aggrave | Règles activées empilées sans effet sur le déclenchement | `SortirOuTenir.cs` | 3 | **C** (essai : 139 tirs) | 5 (laisser éteint) |
| 14 | Pas de pénalty, faute dans la surface ramenée | Choix de spécification | `DuelsAuSol.CommettreLaFaute` | 2 | **C** | 4 |
| 15 | Passes estimées à p = 0,76 en moyenne alors que 85 % réussissent | Estimateur de passe pessimiste (pression 0,2 sur 4 m, f) | `Evaluer` (R37) | 1 | **C** (mesure) | 5 |

### Groupes de causes communes (la partie 4 de l'étape 4 de la méthode)

- **G1, le décalage temporel défense/attaque** explique 1, 6, 7 en partie, la rareté des duels (5) et des contrés. Un correctif.
- **G2, la carte de valeur** explique 3, 8, 9, 12, une grande part de la verticalité (6) et l'absence de circulation. Un remplacement.
- **G3, la physique du dénouement** explique 2 seule, mais la rend déterminante pour tout le reste : *si on corrige les comportements sans elle, les buts resteront trop nombreux*, et si on la corrige sans corriger les comportements, on masquera des défauts par un gardien trop fort.
- **G4, la défense par exceptions** explique 4, 7, 13.
- **G5, la mesure** (11) ne cause aucune anomalie mais empêche de voir les écarts de qualité entre équipes.

---

## PARTIE 5 : RECOMMANDATIONS ARCHITECTURALES

### Mécanismes à conserver absolument

- La **photo unique par pas** et les trois flux de hasard : c'est ce qui rend le moteur déterministe, rejouable, comparable.
- L'architecture **un interrupteur par règle + empreintes de référence** : indispensable pour chaque chantier ci-dessous.
- La **lecture de ligne au temps** (2.2f), la **lecture jusqu'à la rencontre**, le terme de réception, R57 (course au ballon avec temps d'accès), R104 (anticipation d'une passe évidente) : ce sont les meilleurs morceaux du moteur et ils se mêleront bien au pressing sur passe.
- `controle.delai`, `decision.periode` comme *temps de jeu réel* (ne pas les « accélérer » pour gagner de la pression).
- La fermeture des lignes R116-R118 (elle augmente les interceptions et diminue les tirs) : à **réévaluer après** le chantier 1.
- Le journal et les outils de mesure (`--notes-du-porteur`, défense des tirs, compteurs de désignation).

### Corrections locales (petites, sûres, sans changer l'architecture)

1. **Hystérésis de désignation** (cas (e) et (d)) : ne remplacer le désigné qu'à un écart de temps d'accès supérieur à un seuil. Réduit les allers-retours sans toucher au reste. Fichiers : `SortirSurLePorteur.cs`, `LeDefenseurDesigne.Designer`.
2. **Le dribble** : pas de correction locale ; il dépend de la valeur du jeu (chantier 3), car c'est la comparaison avec la conduite et la passe qui l'élimine.
3. **Sources de faute supplémentaires**, une par règle sourcée (maillot, charge, faute sur dribble) : voir chantier 5.
4. **Mesurer dans le lot des équipes différenciées** (voir partie 7).

### Améliorations structurelles (une cause, plusieurs anomalies)

**S1, le pressing sur la passe (cause G1).** Principe de football : un défenseur qui voit la passe partir ferme le receveur pendant le vol (c'est le déclencheur de pressing le plus courant dans le jeu réel). Modification conceptuelle : *le défenseur désigné existe dès la frappe d'une passe*, avec le receveur visé comme « porteur attendu » ; sa cible est le point de cadrage du receveur à l'instant d'arrivée du ballon (rencontre `W`, déjà calculée par `LaLigneDePasse.Prevoir`). Modules : `LeDefenseurDesigne` (`PorteurPourLaDefense`, `Designer`, `CibleDeLOption`), `SortirSurLePorteur`, `CompenserUnPartenaireDepasse`, le tacle (`TacleSelonR80` exige `EstPorteur`), R104. Dépendances : la désignation « sur frappe » doit se terminer à la réception (si le receveur est un autre) et ne pas créer d'aller-retour avec R104 (il lit les mêmes passes). Risques : passes plus souvent interceptées ou « avec anticipation » qui rendent le jeu haché (l'essai le montre : passes 1 696, interceptions 250) ; tests à réécrire pour la nouvelle sémantique (les tests de désignation supposent « ballon tenu »). Tests : voir partie 6.

**S2, une carte de valeur qui lit le jeu (cause G2).** Remplacer V(P) = f(distance au but) par une valeur de **danger** combinant : distance et angle au but, **pression et espace à l'endroit** (adversaires dans un rayon), **ligne de défense** (position relative à la ligne et au gardien), et, pour les passes, ce que le receveur peut faire ensuite (valeur de la meilleure suite, à un pas d'anticipation). Deux exigences : (a) **une seule unité** : tous les termes (tir, passe, conduite, dribble, centre, temporisation) exprimés en « probabilité de but supplémentaire » ou en une grandeur dérivée du même modèle ; (b) **une valeur de conservation positive** quand le lieu est sûr (sinon le moteur ne revient jamais en arrière). Modules : `LePorteurDecide` (`ValeurDuLieu`, `Note`, `Evaluer`), `ReglagesDuPorteur`, `TirerDeLoin` (R113 doit tomber), `NotesDuPorteur` et ses tests. Risques : changement de tout le profil de jeu, donc **rejouer toute la validation de l'étape 2**. À ne faire qu'après S1 et le chantier physique (sinon on règle sur un faux dénouement).

**S3, le dénouement physique (cause G3).** Remplacer le gardien provisoire par un gardien qui se positionne sur la bissectrice, a une portée, un temps de réaction et un plongeon sourcés, et rendre le tir plus réaliste : *dispersion de la visée* (un tireur à 50 vise rarement un point à 1 m du poteau, la précision se dégrade à la pression et à la vitesse), vitesse et trajectoire. La Recherche football doit fournir les comportements (arrêts par distance, par zone) ; les chiffres en découlent. Modules : `TirEtGardien.cs`, `Decision` du gardien (`CibleDuGardien`), `LeBallonJoue` (prise du gardien R70). Dépendance forte : la décision du porteur estime p avec ses propres formules (S2) ; ces deux estimations devront devenir **une seule fonction**.

### Refontes éventuellement nécessaires

Aucune refonte *globale*. Deux remplacements ciblés, déjà décrits : la carte de valeur (S2) et le **déclenchement de la défense** (S1). Pas besoin de toucher la boucle, la photo, les flux, le journal.

### Ce qui est à éviter

- **Ne pas allumer « sortir ou tenir »** (R119-R125) en l'état : il aggrave tirs et buts dans l'essai.
- Ne pas ajuster `tir.valeur` ou `controle.delai` pour « voir moins de tirs » : ces valeurs ne font que déplacer l'échelle (essai : valeur 0,3 → 70 tirs, buts 20,9).
- Ne pas ajouter une règle de plus à la pile avant d'avoir S1.

---

## PARTIE 6 : PLAN DE DÉVELOPPEMENT

Ordre : mesure → temps → dénouement → valeur → contacts → variété. Les chantiers 2 et 3 peuvent se mener en parallèle (modules disjoints).

### Chantier 0 : mesure honnête (avant tout)

- **Objectif** : ne pas se tromper de cible ; voir l'effet du football qu'on corrige.
- **Contenu** : (a) scénarios d'équipes **différenciées** (attributs de 30 à 80, tactiques opposées, gardien différent) ; (b) mesures par *possession* (durée, nombre de passes, pression moyenne, zone atteinte, issue) et par *première touche* (part de décisions à pas ≤ 7, part des tirs) ; (c) calibration du tir : conversion réelle par bande de distance et d'angle, contre l'estimation `p` du porteur ; (d) variance entre graines (écart-type par métrique) pour savoir quand un écart est significatif.
- **Fichiers** : `Mesures/`, `Lot/`, `donnees/equipes/`, `donnees/scenarios/`.
- **Risques** : aucun sur le jeu ; coûts de calcul.
- **Fini quand** : un tableau de bord unique donne ces métriques avec intervalles, et un scénario différencié montre une domination mesurable.

### Chantier 1 : pressing sur la passe (S1)

- **Objectif** : le défenseur peut être à proximité du receveur *quand le ballon arrive*, sans que les nouvelles distances soient fixées pour atteindre un nombre.
- **Dépendances** : chantier 0 ; ne dépend ni de 2 ni de 3.
- **Fichiers** : `LeDefenseurDesigne.cs`, `SortirSurLePorteur.cs`, `CompenserUnPartenaireDepasse.cs`, `AnticiperUnePasse.cs`, `TaclerEtDribbler.cs`.
- **Risques** : oscillations entre R104 et la désignation ; désignation du mauvais joueur sur un transfert rapide ; tests qui supposent « ballon tenu » ; régression sur le tacle sans objet (R114).
- **Tests de validation** : (a) test unitaire : à la frappe, un désigné existe et vise le receveur ; (b) situation de test « passe de 15 m dans l'axe », temps d'arrivée du défenseur contre temps de la balle ; (c) interrupteur éteint = empreintes du 20/12 (`6adb.4c65.52ef` pour la graine 42) ; (d) lot différencié : part de réceptions pressées à moins de 2 m, mesurée **à la réception** ; (e) aucun fichier de test modifié pour masquer.
- **Critères de fin** : à la réception, la pression du porteur est distribuée (pas 63 % à zéro) ; les allers-retours ne dépassent pas leur niveau actuel ; interrupteur éteint = empreintes d'avant.

### Chantier 2 : gardien et tir réalistes (S3), parallèle au 1

- **Objectif** : un dénouement qui reproduit des comportements réels sourcés (positionnement, réaction, dispersion), pour que la décision du porteur n'apprenne pas d'un dénouement faux.
- **Dépendances** : la Recherche football (sources de dispersion et d'arrêt), chantier 0 (calibration).
- **Fichiers** : `TirEtGardien.cs`, `Decision` (cible du gardien), `LeBallonJoue.cs`, réglages `gardien_provisoire.*`, `tir.*`.
- **Risques** : tout le lot change de statistique ; faire attention de **ne pas** régler le gardien pour atteindre 2,7 buts (le gardien reproduit des arrêts réels, le but par match en découle).
- **Tests** : tests de sens (un tir central proche est plus dangereux qu'un tir de 25 m excentré), tests de gardien (bissectrice, plongeon), convergence de l'estimateur de décision et de la physique (même fonction).
- **Fin** : la conversion par bande de distance/angle est comparée aux sources de la Recherche sans avoir été ajustée.

### Chantier 3 : valeur du jeu (S2)

- **Objectif** : le porteur décide sur la qualité de sa situation (pression, espace, ligne de défense) et pas sur la distance au but seule ; conservation, retour, changement d'aile deviennent des choix possibles.
- **Dépendances** : chantiers 1 et 2 (sinon on calibre sur une défense en retard et un gardien faux).
- **Fichiers** : `LePorteurDecide.cs`, `NotesDuPorteur.cs`, `TirerDeLoin.cs` (R113 tombe), `ReglagesDuPorteur`, nouveaux réglages ; `AnticiperUnePasse.cs` lit les mêmes notes.
- **Risques** : le plus gros chantier ; R104 lit les notes du porteur : à vérifier ; tests d'options à réécrire.
- **Tests** : unitaires par option (une situation pour chaque), tests de sens (plus d'adversaires devant → moins de tirs), situations « il vaut mieux revenir en arrière », « il vaut mieux attendre le démarquage » ; comparaison avant/après sur lot différencié.
- **Fin** : les options retenues varient avec le contexte ; R113 retirée sans hausse de tirs sans cause ; la part de passes vers l'arrière et latérales est sourcée et reproduite sans cible.

### Chantier 4 : défense collective (suite du 1)

- **Objectif** : une menace sans ballon est évaluée, deux défenseurs ne marquent pas le même joueur, la ligne se déplace avec la menace.
- **Dépendances** : 1 (temps) et 3 (une notion de danger partagée).
- **Fichiers** : `LaLigneLeMarquageLaCouverture.cs`, `ProtegerLAxe.cs`, `FermerLesLignes.cs` (R116-R118 réévalué, éventuellement allumé), `SortirOuTenir.cs` (rester éteint tant que le chantier 1 n'est pas mesuré).
- **Tests** : S65 à S78 existants + essais de partage de menaces, `0 défenseur dans le cône` en baisse sans augmenter l'aller-retour.
- **Fin** : la défense ferme le cône sans que le nombre de désignations ne monte.

### Chantier 5 : contacts et duels

- **Objectif** : la confrontation existe au-delà du tacle du désigné.
- **Contenu** : (a) plusieurs joueurs peuvent contester un ballon aérien (R57 pour les ballons lobés : plus d'un chasseur par équipe, avec la fenêtre de saut) ; (b) sources de faute sourcées (maillot, charge, faute sur dribble, aérienne) ; (c) pénalty ; (d) protection de balle.
- **Dépendances** : Recherche football (fréquences par type), chantier 1 (plus de contacts naturels).
- **Fichiers** : `DuelsAuSol.cs`, `JeuDeTete.cs`, `CourseAuBallon.cs` (`chasse.k_interception`), `ChanceDuDuelAuSol.cs`.
- **Risques** : sans source, tout chiffre serait une cible ; documenter « sans source » et laisser la Recherche trancher.
- **Fin** : les fautes et duels existent comme *événements* reproduisant des comportements ; la fréquence est lue, pas réglée.

### Chantier 6 : variété (ailes, transitions, courses)

- **Objectif** : centres, débordements, appels en profondeur, contre-attaques deviennent possibles *par choix*.
- **Dépendances** : chantier 3 (valeur de lieux) ; étape 4 du plan (transitions, tempo, `centres`).
- **Fichiers** : `Placement.cs` (démarquage plus large, courses en profondeur), `LePorteurDecide.cs` (conduite vers la ligne de touche/de fond), `LectureDesTactiques.cs` (lire `transition_*`, `tempo`, `patience`).
- **Fin** : chacune des situations de la liste de l'axe 5 apparaît dans un scénario où elle est motivée (un défenseur lent, une aile libre, etc.).

---

## PARTIE 7 : TESTS ET VALIDATION

**Principe.** Le chiffre est un symptôme : un chantier est terminé quand le *comportement* reproduit un fait du football réel, vérifié par une situation isolée et par un lot, pas quand un total passe un seuil.

1. **Tests unitaires** : un par nouvelle règle (une situation de test `donnees/situations/` avec résultat attendu) ; un par interrupteur (éteint = empreinte d'avant, au bit près) ; tests de sens (plus d'espace → plus de tirs).
2. **Tests d'intégration** : lot de 130 matchs (13 scénarios × 10 graines, 4 min 46 s) à chaque jalon ; lot de 1 000 graines pour les écarts de sens rouges (le bilan du 20/12 les marque « à confirmer » sur 15 graines seulement).
3. **Tests de sensibilité tactique** : les 14 tests de sens actuels (10 verts) restent verts ; ajouter la sensibilité à `effort_pressing`, `serrage_marquage`, `risque_passe`, `longueur_passe`.
4. **Simulations sur plusieurs graines** : au moins 200 graines par scénario pour toute métrique comparée, avec écart-type et intervalle de Wilson pour les taux (déjà `specs/equilibrage/wilson.py`).
5. **Non-régression** : les 1 798 tests actuels ; les empreintes `87bd.115b.0fcb`, `6adb.4c65.52ef`, `9843.38ba.bd52`, `6067.dd09.7ec1` pour l'état du 20/12 avec interrupteurs éteints ; jamais d'affaiblissement d'un test.
6. **Analyse statistique** : métriques par possession (voir chantier 0), Wilson sur les proportions, comparaison de distributions (pas seulement de moyennes : durée de possession, distance du tireur, pression à la réception).
7. **Vérification visuelle** : `./simu rejouer` sur 5 matchs représentatifs (une défaite, une domination, un match fermé…), grille de lecture : un expert regarde (a) qui presse le receveur, (b) l'écart entre les lignes, (c) les courses, (d) la position du gardien ; sources dans `recherche/`.

### Indicateurs à suivre (jamais comme cibles)

| Indicateur | Pourquoi |
|---|---|
| Part des tirs pris à ≤ 0,7 s après obtention | Mesure directe de G1 (aujourd'hui 70 %) |
| Pression du porteur à la première décision (part à zéro, médiane de distance de l'adversaire) | Mesure directe de S1 (aujourd'hui 63 % à zéro, 4,3 m) |
| Distance de l'adversaire à la réception d'une passe | Idem, plus parlant pour un spectateur |
| Défenseurs dans le cône et près du tireur à la frappe | Défense de l'axe (aujourd'hui 0,10) |
| Conversion par bande de distance et d'angle, contre l'estimation `p` du porteur | Cohérence décision/physique (S2, S3) |
| Part de passes vers l'avant / latérales / arrière ; changements d'aile ; passes de 30 m et plus | Variété de la circulation |
| Options évaluées et choisies par type (centre, dribble, temporisation) | Variété de décision |
| Allers-retours de désignation, cadreurs dépassés | Stabilité de la défense |
| Fautes par type et par zone ; duels aériens par contestation | Contacts |
| Écart de possession entre équipes de niveaux différents | Sens de la différence de niveau |
| Anomalies techniques, déterminisme, durée par match | **À préserver** |

---

## RÉPONSES AUX DIX QUESTIONS DE LA MISSION

1. **Pourquoi 33,7 buts par match ?** Produit de 113 tirs (4 fois le réel) par 30 % de buts par tir (3 fois). Les tirs viennent de l'asynchronie défense/attaque et d'une carte de valeur qui monte au but (G1, G2) ; la conversion vient d'un dénouement quasi déterministe : visée parfaite sur le coin éloigné, gardien provisoire de portée 2,1 m (G3). Les essais isolent les deux : presser le receveur divise les tirs par 1,8 ; régler le gardien divise les buts par 2 à 18 sans toucher aux tirs.
2. **Pourquoi tirent-ils après réception ?** Parce que la première décision (0,2 s) a lieu quand personne n'a pu réagir, que le tir y a l'échelle la plus grande (1,0 contre 0,3) et que son estimation p ≈ 0,30 est juste dans ce moteur. 78 tirs sur 111 à la première décision.
3. **Pourquoi l'axe est mal protégé ?** Le moteur n'a qu'un acteur actif (le désigné) ; la fermeture de l'axe est limitée à la zone des 25 m, 2 fermeurs, et ne représente que 0,4 % des pas défensifs ; le marquage est partiel (30 %).
4. **Pourquoi les responsabilités changent-elles constamment ?** Classement instantané par temps d'accès, sans hystérésis, relancé à chaque nouveau porteur (toutes les 1,1 s) ; cas (e) et période (hypothèse sur la sensibilité, expérience indiquée).
5. **Pourquoi 1 405 passes ?** Possession très brève (0,5 s), peu de pression (63 % à zéro), pas de valeur de conservation ; la circulation est verticale, pas patiente.
6. **Pourquoi pression et duels sont-ils rares ?** Un seul acteur défensif actif, déclenché trop tard ; fautes uniquement par tacle ; duel aérien à 1,5 m avec un chasseur par équipe.
7. **Pourquoi centres, dribbles, transitions manquent ?** Les centres sont dominés par la conduite vers le but (conditions étroites + valeur faible) ; le dribble est dominé par la conduite et les passes (comparaison de notes) ; les transitions, débordements, appels en profondeur **n'existent pas** dans le moteur (étape 4).
8. **Quels problèmes sont liés ?** G1 (1, 6, 7, 5), G2 (3, 8, 9, 12), G3 (2), G4 (4, 7, 13).
9. **Quelles modifications ont le plus d'impact ?** (1) pressing sur la passe ; (2) physique du tir et du gardien ; (3) carte de valeur qui lit la défense.
10. **Dans quel ordre ?** Mesure → pressing sur la passe → (gardien et tir en parallèle) → valeur du jeu → défense collective → contacts → variété.

---

## ÉLÉMENTS EXAMINÉS ET RESTANT À EXAMINER

**Examinés** : `MoteurAgents.cs` (boucle), `DecisionDesJoueurs.cs`, `LePorteurDecide.cs`, `ReglagesDuPorteur.cs`, `TirerDeLoin.cs`, `LeDefenseurDesigne.cs`, `LaLigneLeMarquageLaCouverture.cs`, `ProtegerLAxe.cs`, `TaclerEtDribbler.cs`, en-têtes de `AnticiperUnePasse.cs`, `CourseAuBallon.cs`, `JeuDeTete.cs`, `DuelsAuSol.cs`, `TirEtGardien.cs`, `TempsDeReaction.cs`, `PhotoDeLInstant.cs`, `Placement.cs` (en-têtes), le fichier de réglages complet, les données d'équipes et de scénarios, le journal et les notes du porteur du match 42, 20 graines pour 18 essais.

**Non examinés en détail** (à faire, sans changer les conclusions ci-dessus) : `SortirSurLePorteur.cs` (R115, logique des rangs), `CompenserUnPartenaireDepasse.cs`, `SortirOuTenir.cs` et `FermerLesLignes.cs` (leurs *effets* sont mesurés, pas leur code), `LeBallonJoue.cs` (contacts de ballon libre), `PhysiqueDuPas.cs` (hors tir, duels), `BallonMort.cs` (remises), la visionneuse, les ~100 fichiers de tests (leur contenu n'est pas audité : leur nombre ne dit pas ce qu'ils garantissent), le moteur factice, et la **vérification visuelle** d'un match (aucune capture n'a été regardée dans cet audit).

**Limites.** 20 graines par essai et un seul scénario (équipes identiques) ; les causes marquées P et H demandent les expériences nommées ; les changements de réglage des essais sont des diagnostics et ne doivent pas être repris. Les scripts d'analyse sont dans `/mnt/project-files/audit/` (`harness.py`, `mk.py`, `an1.py`, `an3.py`) ; la copie de travail est dans `/tmp/audit` et sera perdue avec la session.
