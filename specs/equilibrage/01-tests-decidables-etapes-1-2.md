# Tests décidables du moteur de match, étapes 1 et 2 : la liste et les seuils proposés

Mission Conception du 2026-12-10, tâche 2 sur 3. Auteur : l'Équilibreur (`design-equilibrage`).
Statut : **proposition**. Aucun seuil de ce fichier n'est une décision. `specs/equilibrage/seuils.md` n'existe pas : il sera créé quand Raphaël aura validé cette liste, et cette liste y renverra alors au lieu de recopier les fourchettes (une seule source pour les seuils, comme le demande le plan technique).

**À lire avant tout.**

- **Les sources n'ont pas été relues à l'œil.** Les deux fiches de recherche ont été établies par un outil de consultation, et la Qualité n'a pu ouvrir aucun lien. Chaque chiffre de ce fichier reste à relire à la source avant de devenir un seuil.
- **Aucune simulation n'a été lancée : le moteur n'existe pas.** Ce fichier ne contient aucun résultat mesuré. Les rares calculs à la main sont signalés comme tels.
- **Les commandes `./simu` citées n'existent pas encore.** Elles sont prévues par le plan technique.
- **Les fourchettes sont recopiées telles quelles** de `recherche/statistiques/01-reperes-moteur-etapes-1-2.md` (« fiche statistiques »), lignes marquées « Établi ». Aucune n'est élargie ni déplacée pour tenir compte de ce qui manque au moteur : l'écart attendu est écrit à côté. Les sens viennent de `recherche/tactique/01-effets-tactiques-etapes-1-2.md` (« fiche tactique »).
- **Les noms d'événements et de champs** sont ceux de `specs/moteur-de-match/01-etapes-1-2.md` (« la spécification »), tels quels. Après « Croisement », « Sources » ou le mot « source », R… et S… (R19, S7) désignent les sources des deux fiches de recherche. Une règle de la spécification est toujours écrite « règle R61 », et une situation de test « situation S05 ».
- **Les buts sont exclus**, et avec eux la conversion des tirs et les arrêts.

## Le compte

**Sous cinq, selon la lecture.** Comptée en repères chiffrés établis, hors fragiles, la liste donne : 5 tests sur 4 indicateurs distincts si les fautes et la durée de jeu effectif sont validées (cinq juste en tests, dont un à comparaison affaiblie ; sous cinq en indicateurs) ; 4 tests sur 3 indicateurs sans les fautes ; 2 tests si la durée de jeu effectif n'est pas validée. Elle ne dépasse cinq qu'en ajoutant les deux indicateurs fragiles (7 tests, 6 indicateurs) ou les tests de sens (8 tests appuyés par une source, sur 5 effets). Je ne dis pas quelle lecture vaut pour le garde-fou du board (« moins de cinq tests : retour au board ») : c'est à Raphaël.

Le compte, si toutes les propositions de la spécification sont validées (Q1 à Q7, points 8 à 19) :

| Classe | Tests décidables | Indicateurs ou effets distincts | Lesquels |
|---|---|---|---|
| Établis (repère chiffré, fourchette « Établi ») | 5 | 4 | `ETA1` à `ETA4` : passes par match, passes réussies, tirs par match, tirs pour 100 passes (3 indicateurs : les tirs en donnent deux). `ETA5` : fautes, étape 2, comparaison affaiblie |
| Fragiles (repère chiffré, réserve de la fiche) | 2 | 2 | `FRA1` part de tirs cadrés, `FRA2` dispersion de la possession |
| Sens appuyé par une source | 8 | 5 | `SOU-C1`, `SOU-C4b`, `SOU-C5a`, `SOU-C5b`, `SOU-C6a`, `SOU-C6b`, `SOU-C6c`, `SOU-C9` |
| Sens sans source | 3 | 3 | `NSO-C2`, `NSO-C8`, `NSO-C10` |
| Exécution du réglage (effets de forme F1 à F3) | 4 | 3 | `EXE-F1`, `EXE-F2a`, `EXE-F2b`, `EXE-F3` |
| **Total** | **22** | **17** | |
| Non décidable en l'état, hors compte | 1 | — | `SOU-C4a` (passes entre les lignes) : il manque deux choses dans la spécification |

Quatre limites à lire avec ce tableau.

1. **Tests ou indicateurs.** Un indicateur de la fiche peut donner plusieurs tests (les tirs : par match et pour 100 passes ; l'effet C6 : trois mesures). Ces tests ne sont pas indépendants. Compter en indicateurs ou en effets est la lecture la plus stricte ; les deux colonnes sont données pour que rien ne soit arrondi.
2. **Sous condition.** `ETA1` et `ETA3` (totaux par match) ne sont comparables que si la durée de jeu effectif est fixe et validée (Q6). `ETA5` dépend en plus de Q1. Sans condition aucune, il reste deux tests à repère établi : `ETA2` et `ETA4`.
3. **L'étape 2 n'ajoute presque rien.** À la fin de l'étape 1, 19 des 22 tests sont déjà mesurables. L'étape 2 n'en ajoute que trois : `ETA5` (comparaison affaiblie) et deux tests de sens sans source (`NSO-C8`, `NSO-C10`). Aucun indicateur propre aux duels n'est établi (fiche statistiques, section 2, « Limite à dire au board »). Le verdict de fin d'étape 2 sera donc rendu, pour l'essentiel, sur les tests de l'étape 1 rejoués avec les duels.
4. **À l'étape 1 seule, personne ne peut prendre le ballon dans les pieds d'un joueur** (règle R61 de la spécification). Les repères chiffrés du réel décrivent un football où cela arrive. Voir la convention M9.

### Ce que devient le compte selon les réponses de Raphaël

Une réponse changée à la fois, à partir du tableau ci-dessus. Colonnes : nombre de tests décidables par classe.

| Si Raphaël répond | Établis | Fragiles | Sens sourcé | Sens sans source | Exécution | Total | Ce qui change |
|---|---|---|---|---|---|---|---|
| Tout comme proposé | 5 | 2 | 8 | 3 | 4 | 22 | — |
| Q7 : les fragiles ne comptent pas | 5 | 0 | 8 | 3 | 4 | 20 | `FRA1`, `FRA2` sortent. Repères chiffrés : 5 tests, 4 indicateurs |
| Q1 : pas de fautes à l'étape 2 | 4 | 2 | 8 | 3 | 4 | 21 | `ETA5` tombe. Avec Q7 « non » en plus : 4 tests chiffrés, 3 indicateurs |
| Q6 : deux périodes de 45 minutes d'horloge | 2 | 2 | 8 | 3 | 4 | 19 | `ETA1`, `ETA3`, `ETA5` (totaux par match) cessent d'être comparables. Restent `ETA2`, `ETA4` |
| Q3 : possession comptée en passes | 5 | 1 | 8 | 3 | 4 | 21 | `FRA2` cesse d'être comparable à sa fourchette |
| Q2 : définition large du duel | 5 | 2 | 8 | 1 | 4 | 20 | `NSO-C8` et `NSO-C10` sont à réécrire ; non comptés tant qu'ils ne le sont pas |
| Q4 : pas de ballon mort | 1 | 2 | 8 | 3 | 4 | 18 | `ETA1` à `ETA4` perdent leur appui (spécification, Q4). Toute formule qui lit `remise` ou `remise_en_jeu` est à réécrire |
| Q5 : consignes collectives non branchées | 5 | 2 | 7 | 3 | 3 | 20 | `SOU-C9` devient douteux et `EXE-F3` tombe. `SOU-C1`, `SOU-C4b`, `NSO-C2`, `EXE-F1`, `EXE-F2a` restent, mais en redessinant les photos : ils prouvent alors que les photos sont suivies, pas qu'une consigne marche. `SOU-C6a` à `c`, `NSO-C8`, `NSO-C10` passent par les curseurs de rôle |
| Points 8, 13, 14 (phase à l'étape 1, action des consignes du bloc, zone de relance) | 5 | 2 | 8 | 3 | 4 | 22 | Aucun test ne tombe si la proposition est validée. Refusés, ils ont le même effet que Q5 sur les tests du bloc et de la relance |
| Points 9 à 12, 15 à 19 | 5 | 2 | 8 | 3 | 4 | 22 | Aucun test n'en dépend directement |

Deux autres lectures, qui ne dépendent pas d'une réponse de Raphaël :

- **À la fin de l'étape 1 :** 19 tests (établis 4, fragiles 2, sens sourcé 8, sens sans source 1, exécution 4).
- **Si le repli par zones est déclenché :** 14 tests se calculent à l'identique sur des événements communs aux deux moteurs (`ETA1` à `ETA5`, `FRA1`, `FRA2`, `SOU-C5a`, `SOU-C5b`, `SOU-C6b`, `SOU-C6c`, `NSO-C2`, `NSO-C8`, `NSO-C10`) ; 2 se calculent à la zone près, donc plus grossièrement (`SOU-C1`, `SOU-C4b`) ; 6 sont perdus (`SOU-C6a`, `SOU-C9` et les quatre `EXE`).

## Conventions de méthode, à valider par Raphaël

Ce ne sont pas des repères du football. Ce sont des choix de méthode : aucun ne vient d'une source. Pour chacun : l'option proposée, sa raison en mots simples, et l'autre option.

**M1. Le nombre de matchs : 1 000 par scénario, graines 1 à 1000.**
Raison : c'est la taille du lot que montre le plan technique (`./simu lot --matchs 1000`), et elle se découpe en dix paquets de cent (M3). Les graines sont fixes : le même lot donne toujours le même verdict. Autre option : plus de matchs (verdict plus stable, lot plus long), ou moins.

**M2. La règle des tests à repère chiffré.**
La grandeur est calculée sur les 1 000 matchs du lot. VERT si elle est entre le minimum et le maximum, bornes comprises ; ROUGE sinon. La comparaison se fait sur la valeur non arrondie ; l'affichage arrondit à une décimale. Raison : une seule lecture possible, sans marge ajoutée par moi.

**M3. La règle des tests de sens : dix paquets sur dix.**
Les deux scénarios sont joués sur les mêmes graines. Les 1 000 graines sont découpées en dix paquets de cent (1 à 100, 101 à 200, et ainsi de suite). La grandeur est calculée dans chaque scénario, paquet par paquet, sur l'ensemble des 100 matchs du paquet. VERT si l'écart va dans le sens attendu **dans les dix paquets** ; ROUGE sinon. Une égalité compte comme « pas dans le sens attendu ». Si la grandeur ne peut pas être calculée dans un paquet (aucun tir, par exemple), le test est « NON MESURÉ », jamais vert.
Raison : si le réglage n'avait aucun effet, chaque paquet tomberait d'un côté ou de l'autre comme une pièce de monnaie ; tomber dix fois du bon côté n'arrive qu'une fois sur 1 024 (calcul : un demi, dix fois de suite). Raphaël peut relire les dix lignes lui-même. Autre option : neuf paquets sur dix suffisent (plus tolérant : un faux vert environ une fois sur cent, calcul : 11 sur 1 024).

**M4. Un test de sens ne juge pas la taille de l'effet.**
Aucune source ne donne la taille d'un effet isolé (fiche tactique, « Ce qu'on n'a pas pu établir »). Je ne propose donc aucune taille minimale : ce serait un chiffre inventé. L'écart mesuré est affiché à côté du verdict, sans seuil. Conséquence à connaître : un VERT dit « l'effet existe et va dans le bon sens », pas « il se voit à l'œil ». Le test à l'œil discuté au board n'est pas un test de cette liste.

**M5. Les scénarios de comparaison.**
Seule l'équipe A change un réglage ; l'équipe B garde la tactique `base-442`. On compare les deux crans extrêmes (1 contre 5), pas le cran neutre. Raison : la mesure se lit sur une équipe sans que l'autre bouge, et l'écart est le plus grand que le réglage permet. Les scénarios sont listés plus bas.

**M6. « Bloc étroit » et « bloc large ».**
La largeur du bloc n'est pas une consigne : elle vient des photos. Il faut donc deux tactiques d'essai. Proposition : dans chaque photo `sans_ballon` de la tactique `base-442`, soit v̄ la moyenne des v des dix joueurs de champ ; chaque v devient v̄ + (v − v̄) × 0,7 pour `base-442-etroit`, et v̄ + (v − v̄) × 1,3 pour `base-442-large`, puis v est ramené entre −33 et +33. Raison : c'est la même proportion (0,3) que la valeur de départ `bloc.part_compacite` donne à la compacité, pour comparer la largeur comme on compare la longueur. Ce 0,3 n'est pas un fait du football.

**M7. « Passe longue » : 32 mètres ou plus.**
C'est la borne proposée par la fiche statistiques (section 5, « Passes longues »), déjà marquée « À VALIDER PAR RAPHAËL » parce que deux autres fournisseurs la placent à 30 mètres. Elle ne sert ici qu'à définir une mesure de sens (`SOU-C6a`), jamais de seuil.

**M8. Trois définitions de mesure, sans paramètre.**
- « Passe sans gain de terrain » (`SOU-C4b`) : passe dont le lieu d'arrivée n'est pas plus proche de la ligne de but adverse que le lieu de départ. Une passe latérale qui avance d'un mètre compte donc comme une passe vers l'avant.
- « Séquence » (`SOU-C6c`) : intervalle de ballon en jeu pendant lequel la même équipe reste en possession sans interruption. Elle commence à un événement `possession` ou `remise_en_jeu` ; elle finit au `possession` ou au `ballon_mort` suivant.
- « Écart typique de possession » (`FRA2`) : on prend, match par match, l'écart entre la possession de l'équipe A et 50 ; on élève ces écarts au carré, on en fait la moyenne, on prend la racine carrée.

**M9. À quelle étape un test à repère chiffré compte-t-il pour le compteur de cycles ?**
À l'étape 1 seule, un ballon tenu ne peut pas être pris à son porteur (règle R61) : les duels n'arrivent qu'à l'étape 2. Proposition : les tests `ETA1` à `ETA4`, `FRA1` et `FRA2` sont calculés et affichés dès l'étape 1, mais ne comptent dans « N verts sur M » et dans le compteur de cycles qu'à partir de l'étape 2 ; à l'étape 1 comptent les tests de sens et d'exécution. Raison : régler des valeurs pour compenser l'absence de duels, puis tout régler de nouveau à l'étape 2, userait des cycles pour rien. Autre option : tous les tests comptent dès l'étape 1, comme le suggère la colonne « Mesurable aux étapes 1 et 2 » de la fiche statistiques. Cette question touche la règle des trois cycles décidée par Raphaël : je ne la tranche pas. Les fiches ci-dessous donnent l'étape où le test devient mesurable.

**M10. Le test des tirs cadrés et le compteur de cycles.**
`FRA1` dépend presque directement de deux valeurs de réglage (voir sa fiche). Proposition, à régler avec la Qualité : quelle que soit la réponse à Q7, un cycle où `FRA1` est le seul test devenu vert ne compte pas comme un progrès. Raison : sinon, une seule valeur changée suffirait à « acheter » un cycle. Autre option : il compte comme les autres.

## Définitions communes aux formules

- **Repère d'une équipe.** Pour une position `[x, y]` du journal et une équipe E, u = 52,5 + `sens` de E × x, où `sens` est celui du dernier événement `debut_de_periode`. u est la distance à la ligne de but de E. La largeur se lit par la valeur absolue de y.
- **Équipe d'un événement.** Le champ `equipe`, que la spécification ajoute à tout événement.
- **Ballon en jeu.** Les pas compris entre un événement `remise_en_jeu` et le `ballon_mort` suivant.
- **Équipe en possession à un pas donné.** Celle du dernier événement `possession` (champ `equipe`), comme dans le tableau « Ce que le journal permet de calculer » de la spécification.
- **Passe tentée.** Événement `passe` dont `remise` n'est pas `touche`. Les événements `centre` et `degagement` ne sont pas des passes.
- **Passe jugée.** Passe tentée dont `issue` n'est pas `sans_suite`.
- **Passe réussie.** Passe jugée dont `issue` est `recue`.
- **Longueur d'une passe.** Distance entre `position` et `arrivee`.
- **Tir.** Tout événement `tir`, que son `issue` soit `cadre`, `non_cadre` ou `contre`.
- **Joueur de champ.** Tout joueur dont le champ `gardien` du fichier d'équipe vaut « non ».
- **Couloirs extérieurs.** Les couloirs 1 et 5 de la règle R20 : valeur absolue de y supérieure à 20,4.

## Les scénarios

Le scénario `base` est celui de la spécification (« Le scénario de base ») : `equipe-a` contre `equipe-b`, tous les attributs à 50, tactique `base-442` des deux côtés. Les quatorze scénarios de comparaison ci-dessous ne changent **qu'une ligne de la tactique de l'équipe A** ; tout le reste est celui de `base`. Ces fichiers n'existent pas : ils seront écrits dans `jeu/donnees/scenarios/` avec le code.

| Paire | Premier scénario | Second scénario | Le seul réglage qui change, pour l'équipe A | Tests |
|---|---|---|---|---|
| Hauteur du bloc | `bloc-hauteur-1` | `bloc-hauteur-5` | Consigne `bloc.hauteur` : cran 1, cran 5 | `SOU-C1`, `NSO-C2`, `EXE-F1` |
| Compacité | `compacite-1` | `compacite-5` | Consigne `bloc.compacite` : cran 1, cran 5 | `SOU-C4a`, `SOU-C4b`, `EXE-F2a` |
| Largeur du bloc | `bloc-large` | `bloc-etroit` | Tactique `base-442-large`, `base-442-etroit` (M6) | `SOU-C5a`, `SOU-C5b`, `EXE-F2b` |
| Relance | `relance-courte` | `relance-longue` | Consigne `relance.type` : `courte`, `longue` | `SOU-C6a`, `SOU-C6b`, `SOU-C6c`, `NSO-C8` |
| Tirs de loin | `tirs-de-loin-1` | `tirs-de-loin-5` | Consigne `dernier_tiers.tirs_de_loin` : cran 1, cran 5 | `SOU-C9` |
| Largeur en progression | `largeur-1` | `largeur-5` | Consigne `progression.largeur` : cran 1, cran 5 | `EXE-F3` |
| Agressivité | `agressivite-1` | `agressivite-5` | Consigne `bloc.agressivite_tacles` : cran 1, cran 5 | `NSO-C10` |

Un lot complet joue donc quinze scénarios, soit 15 000 matchs. Sa durée n'est pas connue : aucun moteur n'existe.

## Les tests

Chaque fiche a les mêmes champs. « Ce que Raphaël lance » est le même partout : `./simu lot --matchs 1000` (commande prévue, pas encore construite), puis la ligne du tableau qui porte l'identifiant du test, avec « Mesuré », « Attendu » et le mot VERT ou ROUGE. Pour voir un test de sens de ses yeux : `./simu rejouer --graine 7 --scenario <premier scénario>`, puis la même commande avec le second scénario.

### A. Repères chiffrés établis

#### `ETA1`. Passes par match

- **Identifiant, étape :** `ETA1`, étape 1.
- **Ce qu'on mesure :** le nombre de passes tentées des deux équipes, divisé par le nombre de matchs. Formule : nombre d'événements `passe` dont `remise` n'est pas `touche`, sur tout le lot, divisé par 1 000.
- **Scénario :** `base`.
- **Nombre de matchs :** 1 000 (M1).
- **Repère :** minimum 850, maximum 950, en passes par match, touches non comptées.
- **D'où il vient :** fiche statistiques, section 1, indicateur 1, « Fourchettes, premières divisions », ligne « Établi » ; repris en section 5, ligne « Volume de passes, total ». Croisement : R2 et R19 ; R24 et R21 en appui.
- **Solidité :** établi. **Décidable sous condition :** la fourchette vaut pour 55 à 58 minutes de jeu effectif. Le test n'est comparable que si Raphaël valide une durée de jeu effectif fixe (Q6) et si `match.jeu_effectif_par_periode` reste dans cette fourchette (valeur de départ : 56 minutes par match). Cette valeur ne se règle pas pour faire passer un test.
- **Vert ou rouge :** règle M2.
- **Écart connu avec le réel :** vers le haut si la possession n'est jamais disputée, faute de pressing (raisonnement de la fiche de recherche, sans source). Les relances du gardien provisoire comptent toutes comme des passes, alors que le premier fournisseur écarte les relances à la main (source R1). Les centres ne sont pas comptés, comme chez ce fournisseur ; le second ne dit pas s'il les compte.
- **Moteurs :** événements communs aux deux moteurs.
- **Dépend de :** Q6 (condition), Q4 (le champ `remise` sert à écarter les touches).
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `ETA1`.

#### `ETA2`. Taux de passes réussies

- **Identifiant, étape :** `ETA2`, étape 1.
- **Ce qu'on mesure :** 100 × passes réussies / passes jugées, les deux équipes ensemble, sur tout le lot. Soit : événements `passe` (`remise` autre que `touche`) d'`issue` `recue`, divisés par les événements `passe` (`remise` autre que `touche`) d'`issue` autre que `sans_suite`.
- **Scénario :** `base`.
- **Nombre de matchs :** 1 000 (M1).
- **Repère :** minimum 77, maximum 86, en pourcentage.
- **D'où il vient :** fiche statistiques, section 1, indicateur 2, « Fourchettes, premières divisions », ligne « Établi » ; section 5, ligne « Taux de passes réussies, toutes passes ». Croisement : R2, R19, R21, R26.
- **Solidité :** établi, **borne basse contestée** : une étude (source R17) placerait des moyennes entre 72 et 77 %. Je garde 77, la borne de la fiche.
- **Vert ou rouge :** règle M2.
- **Écart connu avec le réel :** vers le haut, parce qu'il n'y a pas de pressing (raisonnement de la fiche de recherche, sans source). Aucun des taux réels n'est « hors remises en jeu », sauf celui d'une source non comptée : la mesure garde donc les six mètres et les coups francs.
- **Moteurs :** événements communs.
- **Dépend de :** Q4 (champ `remise`).
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `ETA2`.

#### `ETA3`. Tirs par match

- **Identifiant, étape :** `ETA3`, étape 1.
- **Ce qu'on mesure :** le nombre d'événements `tir` des deux équipes, toutes issues confondues, divisé par 1 000.
- **Scénario :** `base`.
- **Nombre de matchs :** 1 000 (M1).
- **Repère :** minimum 23, maximum 28, en tirs par match, coups de pied arrêtés compris.
- **D'où il vient :** fiche statistiques, section 1, indicateur 3, « Fourchettes, premières divisions », première ligne « Établi ». Croisement : R5, R7, R19, R21, R23, R16.
- **Solidité :** établi. **Décidable sous condition :** comme `ETA1`, un total par match suppose une durée de jeu effectif fixe et validée (Q6).
- **Vert ou rouge :** règle M2.
- **Écart connu avec le réel :** vers le bas. Le moteur n'a ni corner, ni penalty, ni coup franc travaillé : les tirs qui en naissent manquent. Leur part est d'au moins 4,5 à 6,5 % d'après deux lectures d'un même fournisseur ; la part réelle est plus grande et n'est pas établie (fiche statistiques, sections 5 et 6). Le repère est donc trop haut pour ce moteur, d'une quantité inconnue. Je ne le déplace pas.
- **Moteurs :** événements communs.
- **Dépend de :** Q6 (condition), Q4 (pas de corner).
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `ETA3`.

#### `ETA4`. Tirs pour 100 passes

- **Identifiant, étape :** `ETA4`, étape 1.
- **Ce qu'on mesure :** 100 × nombre d'événements `tir` / nombre de passes tentées, les deux équipes ensemble, sur tout le lot.
- **Scénario :** `base`.
- **Nombre de matchs :** 1 000 (M1).
- **Repère :** minimum 2,5, maximum 3,4, en tirs pour 100 passes.
- **D'où il vient :** fiche statistiques, section 1, indicateur 3, « Fourchettes », ligne « Établi par calcul à l'intérieur de trois fournisseurs » ; section 5, ligne « Volume de tirs ». Calculs de la fiche sur R19, R7 et R2, R16, R21.
- **Solidité :** établi, par calcul de la fiche. C'est un taux : il ne dépend pas de la durée de jeu effectif.
- **Vert ou rouge :** règle M2.
- **Écart connu avec le réel :** vers le bas, pour la même raison que `ETA3` (pas de tirs sur coup de pied arrêté). **Ce test n'est pas indépendant de `ETA1` et `ETA3`** : c'est leur rapport. Il vaut surtout si Q6 n'est pas validée.
- **Moteurs :** événements communs.
- **Dépend de :** Q4.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `ETA4`.

#### `ETA5`. Fautes par équipe et par match

- **Identifiant, étape :** `ETA5`, étape 2.
- **Ce qu'on mesure :** le nombre d'événements `faute` du lot, divisé par 2 000 (deux équipes, 1 000 matchs).
- **Scénario :** `base`.
- **Nombre de matchs :** 1 000 (M1).
- **Repère :** minimum 13,5, maximum 17, en fautes par équipe et par match.
- **D'où il vient :** fiche statistiques, section 1, indicateur 6, « Fourchette » ; section 5, ligne « Fautes, si elles existent à l'étape 2 ». Croisement : R16, R21, R22, R23.
- **Solidité :** établi dans le réel. **Décidable sous deux conditions :** les fautes existent dès l'étape 2 (Q1) et la durée de jeu effectif est fixe et validée (Q6).
- **Vert ou rouge :** règle M2.
- **Écart connu avec le réel :** vers le bas, de taille inconnue. Le moteur ne connaît que la faute née d'un tacle (règle R82) : ni faute dans un duel aérien, ni main, ni obstruction. La part des fautes de tacle dans le réel n'a été lue dans aucune source. Ma lecture (raisonnement de l'Équilibreur, sans source) : un total au-dessus du maximum serait un vrai signal, puisque les seules fautes de tacle dépasseraient toutes les fautes du réel ; un total sous le minimum est attendu et n'apprend rien. Je ne transforme pas la fourchette en simple plafond : ce serait la déplacer. La comparaison est donc affaiblie, et ce test est à compter avec cette réserve.
- **Moteurs :** événements communs.
- **Dépend de :** Q1, Q6 (conditions).
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `ETA5`.

### B. Repères chiffrés fragiles

#### `FRA1`. Part de tirs cadrés

- **Identifiant, étape :** `FRA1`, étape 1.
- **Ce qu'on mesure :** 100 × événements `tir` d'`issue` `cadre` / événements `tir` d'`issue` `cadre`, `non_cadre` ou `contre`, les deux équipes ensemble, sur tout le lot. Un tir contré par un joueur de champ n'est pas cadré (règles R55 et R56), comme chez le fournisseur qui le précise (source R1).
- **Scénario :** `base`.
- **Nombre de matchs :** 1 000 (M1).
- **Repère :** minimum 35, maximum 41, en pourcentage des tirs.
- **D'où il vient :** fiche statistiques, section 1, indicateur 4, « Fourchette » et « Classement » ; section 5, ligne « Part de tirs cadrés ». Croisement : R21, R22, R23 ; R6 en appui partiel.
- **Solidité :** **fragile**, pour trois raisons.
  1. Celle de la fiche : la comparaison dépend de la part de tirs contrés, inconnue dans le réel, et deux des trois fournisseurs ne disent pas comment ils classent un tir contré.
  2. Celle que signale l'auteur de la spécification (Q7), et que je confirme : la mesure dépend presque directement de deux valeurs de réglage, `tir.erreur_angle` et `tir.erreur_hauteur`, et de la règle de visée (règle R42). Calcul à la main sur l'exemple 2 de la spécification (tireur à 16 mètres, attributs à 50, sans pression, cône vide, valeurs de départ ; ce n'est pas une mesure) : environ trois tirs sur quatre y seraient cadrés. Changer une seule de ces deux valeurs déplace ce chiffre. Un VERT prouve donc un réglage, pas la crédibilité du moteur.
  3. Le point visé dépend de la position du gardien provisoire (règle R42), qui sera remplacé à l'étape 7 : la mesure bougera à ce moment-là.
- **Vert ou rouge :** règle M2. Voir aussi M10.
- **Écart connu avec le réel :** incertain. Un tireur réel vise loin d'un vrai gardien ; un moteur sans vrai gardien cadrera sans doute davantage (raisonnement de la fiche de recherche, sans source).
- **Moteurs :** `tir.issue` est commun aux deux moteurs.
- **Dépend de :** Q7.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `FRA1`.

#### `FRA2`. Dispersion de la possession d'un match à l'autre

- **Identifiant, étape :** `FRA2`, étape 1.
- **Ce qu'on mesure :** pour chaque match, la possession de l'équipe A : 100 × pas de ballon en jeu où A est en possession / pas de ballon en jeu. Puis l'écart typique de possession sur les 1 000 matchs (M8).
- **Scénario :** `base`.
- **Nombre de matchs :** 1 000 (M1).
- **Repère :** minimum 7,5, maximum 8,5, en points de possession autour de 50 %.
- **D'où il vient :** fiche statistiques, section 1, indicateur 5, « Fourchettes », ligne « Établi, avec un second chiffre obtenu par calcul » ; section 5, ligne « Possession d'un match à l'autre ». R23 lu ; R22 par calcul de la fiche.
- **Solidité :** **fragile**. Le second fournisseur n'entre que par un calcul de la fiche.
- **Vert ou rouge :** règle M2.
- **Écart connu avec le réel :** entre deux équipes de force égale aux réglages identiques, la possession sera sans doute plus resserrée que dans le réel (raisonnement de la fiche de recherche, sans source). Dans le réel, la dispersion vient aussi des écarts de niveau et de style entre équipes, que le scénario `base` n'a pas. Un ROUGE par le bas est donc attendu et n'apprendrait rien.
- **Moteurs :** événements communs (`possession`, `remise_en_jeu`, `ballon_mort`).
- **Dépend de :** Q7, Q3 (possession en temps).
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `FRA2`.

### C. Sens appuyé par une source

Pour tous les tests de sens : 1 000 matchs par scénario sur les mêmes graines (M1), règle des dix paquets (M3), aucune taille d'effet exigée (M4). Solidité commune : **sens seulement** ; l'ampleur n'est établie pour aucun effet (fiche tactique, « Ce qu'on n'a pas pu établir »).

#### `SOU-C1`. Bloc plus haut, ballons récupérés plus haut

- **Identifiant, étape :** `SOU-C1`, étape 1.
- **Ce qu'on mesure :** la hauteur moyenne des récupérations de A, en mètres. Formule : moyenne de u (repère de A) du champ `position`, sur les événements `possession` dont `equipe` est A et dont `issue` est `interception`, `tacle` ou `ballon_libre`. Les causes `remise` et `gardien` sont écartées : le lieu d'une remise est fixé par la règle R65, et ce qui dépend du gardien provisoire est hors des tests (règle R74).
- **Scénarios :** `bloc-hauteur-1` et `bloc-hauteur-5`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus grande dans `bloc-hauteur-5` que dans `bloc-hauteur-1`.
- **D'où il vient :** fiche tactique, effet C1 ; « Ce que ça implique pour le jeu », point 3. Sources : S1 (constat sans chiffre), S23 ; S7 en illustration.
- **Solidité :** sens seulement, appuyé par une source.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** dans le réel, cette mesure mêle le placement et le pressing ; seule la part due au placement apparaîtra ici (fiche tactique, C1, « Limite »). À l'étape 1, il n'y a pas de tacle : seules les interceptions et les ballons libres comptent.
- **Moteurs :** événements communs ; le lieu est au mètre dans le moteur à agents, à la zone près dans le repli (quatre bandes de 26,25 mètres).
- **Dépend de :** Q5, point 13.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `SOU-C1`.

#### `SOU-C4a`. Bloc compact, moins de passes adverses entre les lignes : NON DÉCIDABLE EN L'ÉTAT

- **Identifiant, étape :** `SOU-C4a`, étape 1.
- **Ce qu'on voudrait mesurer :** le nombre par match de passes réussies de B dont `arrivee` se trouve, au pas `pas_fin`, entre la ligne défensive et la ligne du milieu de A.
- **Scénarios :** `compacite-1` et `compacite-5`, 1 000 matchs chacun. **Sens attendu :** grandeur plus petite dans `compacite-5` que dans `compacite-1` ; règle M3.
- **D'où il vient :** fiche tactique, effet C4, première mesure. Sources : S1, S4 ; mécanisme S16, S17.
- **Pourquoi il n'est pas décidable :** la spécification ne définit que la ligne défensive (règle R22) ; elle ne dit pas ce qu'est la « ligne du milieu ». Et le journal ne dit pas quels joueurs forment la ligne défensive. Voir « Ce qui manque dans la spécification ». Je n'invente ni la définition ni le champ.
- **Hors compte** tant que ces deux points manquent. S'ils sont ajoutés : sens seulement, appuyé par une source ; agents seulement (positions des joueurs lues dans la `trame`).

#### `SOU-C4b`. Bloc compact, jeu adverse repoussé

- **Identifiant, étape :** `SOU-C4b`, étape 1.
- **Ce qu'on mesure :** la part des passes de B qui ne gagnent pas de terrain, en pourcentage. Formule : 100 × passes jugées de B, de `remise` `non`, dont u de `arrivee` est inférieur ou égal à u de `position` (repère de B), divisées par les passes jugées de B de `remise` `non`.
- **Scénarios :** `compacite-1` et `compacite-5`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus grande dans `compacite-5` que dans `compacite-1`.
- **D'où il vient :** fiche tactique, effet C4, deuxième mesure (« part des passes adverses jouées latéralement ou en retrait »). Sources : S1, S4.
- **Solidité :** sens seulement, appuyé par une source. **Ampleur contestée** (S21, S18, résumés seuls).
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** la mesure de la fiche compte aussi les passes latérales qui avancent un peu ; la mienne, sans paramètre, ne les compte pas (M8). Ce test ne remplace pas `SOU-C4a` : il mesure l'autre moitié de l'effet.
- **Moteurs :** événements communs ; à la zone près dans le repli.
- **Dépend de :** Q5, point 13, Q4 (champ `remise`).
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `SOU-C4b`.

#### `SOU-C5a`. Bloc étroit, jeu adverse reçu dans les couloirs

- **Identifiant, étape :** `SOU-C5a`, étape 1.
- **Ce qu'on mesure :** la part des passes réussies de B reçues dans un couloir extérieur, en pourcentage. Formule : 100 × passes réussies de B, de `remise` `non`, dont la valeur absolue de y de `arrivee` dépasse 20,4, divisées par les passes réussies de B de `remise` `non`.
- **Scénarios :** `bloc-large` et `bloc-etroit` (M6).
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus grande dans `bloc-etroit` que dans `bloc-large`.
- **D'où il vient :** fiche tactique, effet C5. Sources : S5, S2, S3 (tendances de tournoi et avis d'experts, pas une mesure isolée).
- **Solidité :** sens seulement, appuyé par une source.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** aucun chiffre réel n'isole cet effet.
- **Moteurs :** événements communs, et sans perte : les couloirs extérieurs sont des zones du repli.
- **Dépend de :** M6 ; Q4 (champ `remise`). Ne dépend pas de Q5.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `SOU-C5a`.

#### `SOU-C5b`. Bloc étroit, plus de centres adverses

- **Identifiant, étape :** `SOU-C5b`, étape 1.
- **Ce qu'on mesure :** le nombre d'événements `centre` de B par match.
- **Scénarios :** `bloc-large` et `bloc-etroit`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus grande dans `bloc-etroit` que dans `bloc-large`.
- **D'où il vient :** fiche tactique, effet C5, seconde mesure. Sources : S5, S2, S3.
- **Solidité :** sens seulement, appuyé par une source.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** on compte les centres tentés ; ce qu'ils deviennent dépend des appels (étape 3) et du gardien (étape 7) (fiche tactique, C5, « Limite »). Même effet que `SOU-C5a`, autre mesure : les deux tests ne sont pas indépendants.
- **Moteurs :** événements communs.
- **Dépend de :** M6.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `SOU-C5b`.

#### `SOU-C6a`. Jeu long, plus de passes longues

- **Identifiant, étape :** `SOU-C6a`, étape 1.
- **Ce qu'on mesure :** la part de passes longues de A, en pourcentage. Formule : 100 × passes jugées de A dont la longueur est d'au moins 32 mètres (M7), divisées par les passes jugées de A.
- **Scénarios :** `relance-courte` et `relance-longue`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus grande dans `relance-longue` que dans `relance-courte`.
- **D'où il vient :** fiche tactique, effet C6. Définition de la passe longue : S8, S9 ; fiche statistiques, section 5, « Passes longues ».
- **Solidité :** sens seulement, appuyé par une source. La borne de 32 mètres est « à valider » dans la fiche statistiques.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** la consigne `relance.type` n'agit qu'en phase de relance (règle R39) : son effet est dilué dans l'ensemble des passes. La longueur d'une passe interceptée s'arrête au lieu de l'interception.
- **Moteurs :** **agents seulement** en pratique : une longueur à la zone près ne permet pas de placer une borne à 32 mètres.
- **Dépend de :** Q5, points 8 et 14 (phase de relance), M7.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `SOU-C6a`.

#### `SOU-C6b`. Jeu long, moins de passes réussies

- **Identifiant, étape :** `SOU-C6b`, étape 1.
- **Ce qu'on mesure :** le taux de passes réussies de A, en pourcentage : 100 × passes réussies de A / passes jugées de A.
- **Scénarios :** `relance-courte` et `relance-longue`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus petite dans `relance-longue` que dans `relance-courte`.
- **D'où il vient :** fiche tactique, effet C6. Sources : S12 et S10, pour le sens et sans chiffre.
- **Solidité :** sens seulement, appuyé par une source.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** une source nuance : plus de longs ballons sans baisse visible de la précision d'ensemble, sur cinquante matchs (S9). Même dilution que `SOU-C6a`.
- **Moteurs :** événements communs.
- **Dépend de :** Q5, points 8 et 14, Q4.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `SOU-C6b`.

#### `SOU-C6c`. Jeu long, séquences plus courtes

- **Identifiant, étape :** `SOU-C6c`, étape 1.
- **Ce qu'on mesure :** le nombre de passes par séquence de A. Formule : passes tentées de A, divisées par le nombre de séquences de A (M8).
- **Scénarios :** `relance-courte` et `relance-longue`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus petite dans `relance-longue` que dans `relance-courte`.
- **D'où il vient :** fiche tactique, effet C6. Sources : S7 (illustration), S6 et S25 (définitions).
- **Solidité :** sens seulement, appuyé par une source. Même effet que `SOU-C6a` et `SOU-C6b` : les trois tests ne sont pas indépendants.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** ma définition de la séquence (M8) n'est pas celle d'un fournisseur ; elle ne sert qu'à comparer deux scénarios entre eux.
- **Moteurs :** événements communs.
- **Dépend de :** Q5, points 8 et 14, Q4.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `SOU-C6c`.

#### `SOU-C9`. Tirs de loin : des tirs pris de plus loin

- **Identifiant, étape :** `SOU-C9`, étape 1.
- **Ce qu'on mesure :** la distance moyenne des tirs de A, en mètres. Formule : moyenne, sur les événements `tir` de A, de la distance entre `position` et le centre du but adverse (u = 105 dans le repère de A, y = 0).
- **Scénarios :** `tirs-de-loin-1` et `tirs-de-loin-5`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus grande dans `tirs-de-loin-5` que dans `tirs-de-loin-1`.
- **D'où il vient :** fiche tactique, effet C9. Sources : S11, S14.
- **Solidité :** sens seulement, appuyé par une source.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** on mesure le lieu des tirs, pas ce qu'ils valent en buts : cela dépend du gardien (étape 7). Les sources réelles se contredisent sur la distance moyenne des tirs : aucun repère chiffré n'en est tiré.
- **Moteurs :** **agents seulement** (lieu du tir au mètre).
- **Dépend de :** Q5 (avec l'autre option, l'effet devient douteux selon la spécification).
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `SOU-C9`.

### D. Sens sans source

Mêmes règles que la section C. La fiche tactique les classe « sens seulement » : aucune source lue ne les mesure. Un ROUGE n'y contredirait donc aucune source ; il dirait seulement que le moteur ne fait pas ce que le bon sens attend.

#### `NSO-C2`. Bloc bas, terrain cédé

- **Identifiant, étape :** `NSO-C2`, étape 1.
- **Ce qu'on mesure :** la part des passes de B jouées dans le camp de A, en pourcentage. Formule : 100 × passes tentées de B, de `remise` `non`, dont u de `position` (repère de A) est inférieur à 52,5, divisées par les passes tentées de B de `remise` `non`.
- **Scénarios :** `bloc-hauteur-1` et `bloc-hauteur-5`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus grande dans `bloc-hauteur-1` que dans `bloc-hauteur-5`.
- **D'où il vient :** fiche tactique, effet C2 ; « Ce que ça implique pour le jeu », point 4 : c'est la moitié « cède le terrain » de la seule vérité tactique du doc qui soit décidable à ces étapes.
- **Solidité :** sens seulement, **sans source**.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** aucun chiffre réel n'a été lu pour cette mesure. La possession n'est pas cette mesure.
- **Moteurs :** événements communs, et sans perte : le camp de A est fait des hauteurs 1 et 2.
- **Dépend de :** Q5, point 13, Q4.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `NSO-C2`.

#### `NSO-C8`. Jeu long, plus de duels aériens

- **Identifiant, étape :** `NSO-C8`, étape 2.
- **Ce qu'on mesure :** le nombre d'événements `duel` de `type` `aerien`, par match.
- **Scénarios :** `relance-courte` et `relance-longue`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus grande dans `relance-longue` que dans `relance-courte`.
- **D'où il vient :** fiche tactique, effet C8.
- **Solidité :** sens seulement, **sans source**.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** aucun total réel de duels n'est comparable (fiche statistiques, « Les duels »).
- **Moteurs :** événements communs.
- **Dépend de :** Q2 (définition du duel), Q5, points 8 et 14.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `NSO-C8`.

#### `NSO-C10`. Tacles plus agressifs, plus de tacles tentés

- **Identifiant, étape :** `NSO-C10`, étape 2.
- **Ce qu'on mesure :** le nombre par match d'événements `duel` de `type` `sol`, de `declencheur` `tacle` ou `tacle_et_dribble`, dont le `defenseur` est un joueur de A.
- **Scénarios :** `agressivite-1` et `agressivite-5`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus grande dans `agressivite-5` que dans `agressivite-1`.
- **D'où il vient :** fiche tactique, effet C10.
- **Solidité :** sens seulement, **sans source**. Ce test est proche d'un test d'exécution : la consigne abaisse directement le seuil du tacle (règle R80).
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** aucun chiffre réel.
- **Moteurs :** événements communs.
- **Dépend de :** Q2, Q5. L'équipe du `defenseur` est à préciser (voir « Ce qui manque dans la spécification »).
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `NSO-C10`.

### E. Exécution du réglage (effets de forme)

Mêmes règles que la section C. Ces tests prouvent que le moteur exécute le réglage, pas que le réglage change le match (fiche tactique, « Ce que ça implique pour le jeu », point 2). Ils se mesurent sur les positions des lignes `trame` : ils sont tous **agents seulement** et seraient perdus en cas de repli (plan technique, « Le verdict »). Les mesures se prennent sur les pas où le ballon est en jeu.

#### `EXE-F1`. Bloc plus haut, dernier défenseur plus haut

- **Identifiant, étape :** `EXE-F1`, étape 1.
- **Ce qu'on mesure :** la hauteur moyenne du dernier défenseur de A sans ballon, en mètres. Formule : moyenne, sur les lignes `trame` où B est en possession, du plus petit u (repère de A) parmi les joueurs de champ de A.
- **Scénarios :** `bloc-hauteur-1` et `bloc-hauteur-5`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus grande dans `bloc-hauteur-5` que dans `bloc-hauteur-1`.
- **D'où il vient :** fiche tactique, effet F1. Sources de la mesure : S4, S1, S23.
- **Solidité :** exécution du réglage. Mesure sourcée, sens non sourcé : il tient à la définition du réglage.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** la fiche mesure la ligne défensive entière ; je mesure son joueur le plus bas, parce que le journal ne dit pas qui forme la ligne.
- **Moteurs :** agents seulement.
- **Dépend de :** Q5, point 13 ; le contenu de la `trame`.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `EXE-F1`. À l'œil : situation S05 de la spécification.

#### `EXE-F2a`. Bloc plus compact, bloc plus court

- **Identifiant, étape :** `EXE-F2a`, étape 1.
- **Ce qu'on mesure :** la longueur moyenne du bloc de A sans ballon, en mètres. Formule : moyenne, sur les lignes `trame` où B est en possession, de (plus grand u − plus petit u) parmi les joueurs de champ de A.
- **Scénarios :** `compacite-1` et `compacite-5`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus petite dans `compacite-5` que dans `compacite-1`.
- **D'où il vient :** fiche tactique, effet F2 (longueur). Sources de la mesure : S1, S4.
- **Solidité :** exécution du réglage. Mesure sourcée, sens non sourcé.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** aucun repère chiffré n'en est tiré.
- **Moteurs :** agents seulement.
- **Dépend de :** Q5, point 13 ; le contenu de la `trame`.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `EXE-F2a`. À l'œil : situation S06.

#### `EXE-F2b`. Photos plus resserrées, bloc moins large

- **Identifiant, étape :** `EXE-F2b`, étape 1.
- **Ce qu'on mesure :** la largeur moyenne du bloc de A sans ballon, en mètres. Formule : moyenne, sur les lignes `trame` où B est en possession, de (plus grand y − plus petit y) parmi les joueurs de champ de A.
- **Scénarios :** `bloc-large` et `bloc-etroit`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus petite dans `bloc-etroit` que dans `bloc-large`.
- **D'où il vient :** fiche tactique, effet F2 (largeur). Sources de la mesure : S1, S4.
- **Solidité :** exécution du réglage. Mesure sourcée, sens non sourcé. Ce test prouve que les photos sont suivies.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** aucun repère chiffré n'en est tiré.
- **Moteurs :** agents seulement.
- **Dépend de :** M6 ; le contenu de la `trame`. Ne dépend pas de Q5.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `EXE-F2b`.

#### `EXE-F3`. Largeur demandée, équipe plus large avec le ballon

- **Identifiant, étape :** `EXE-F3`, étape 1.
- **Ce qu'on mesure :** la largeur moyenne de A en attaque placée, en mètres. Formule : moyenne, sur les lignes `trame` où A est en possession et où le dernier événement `phase` a pour `issue` `attaque_placee`, de (plus grand y − plus petit y) parmi les joueurs de champ de A.
- **Scénarios :** `largeur-1` et `largeur-5`.
- **Nombre de matchs :** 1 000 par scénario.
- **Sens attendu :** grandeur plus grande dans `largeur-5` que dans `largeur-1`.
- **D'où il vient :** fiche tactique, effet F3. Sources : S18 (résumé seul), S19 (pas du football à onze), S20 (une seule équipe).
- **Solidité :** exécution du réglage. La fiche dit le sens sourcé, sur des sources minces.
- **Vert ou rouge :** règle M3.
- **Écart connu avec le réel :** aucun repère chiffré n'en est tiré.
- **Moteurs :** agents seulement.
- **Dépend de :** Q5, point 8 (détection de la phase) ; le contenu de la `trame`.
- **Ce que Raphaël lance et lit :** `./simu lot --matchs 1000`, ligne `EXE-F3`. À l'œil : situation S07.

## Tableau récapitulatif

Les colonnes sont celles que le plan technique prévoit pour `specs/equilibrage/seuils.md`. Les noms de la colonne `grandeur` sont des propositions : le module Mesures n'existe pas. Pour un test de sens, la grandeur est calculée dans les deux scénarios et le verdict porte sur leur écart, second scénario moins premier.

| `test` | `grandeur` | `scenario` | `minimum` | `maximum` | `unite` | `etape` | `source` |
|---|---|---|---|---|---|---|---|
| `ETA1` | `passes_par_match` | `base` | 850 | 950 | passes par match | 1 | Fiche statistiques, indicateur 1, « Établi ». Sous condition Q6 |
| `ETA2` | `taux_passes_reussies` | `base` | 77 | 86 | % | 1 | Fiche statistiques, indicateur 2, « Établi », borne basse contestée |
| `ETA3` | `tirs_par_match` | `base` | 23 | 28 | tirs par match | 1 | Fiche statistiques, indicateur 3, « Établi ». Sous condition Q6 |
| `ETA4` | `tirs_pour_100_passes` | `base` | 2,5 | 3,4 | tirs pour 100 passes | 1 | Fiche statistiques, indicateur 3, « Établi par calcul » |
| `ETA5` | `fautes_par_equipe_par_match` | `base` | 13,5 | 17 | fautes par équipe et par match | 2 | Fiche statistiques, indicateur 6. Sous conditions Q1 et Q6 |
| `FRA1` | `part_tirs_cadres` | `base` | 35 | 41 | % | 1 | Fiche statistiques, indicateur 4. Fragile |
| `FRA2` | `ecart_typique_possession` | `base` | 7,5 | 8,5 | points de possession | 1 | Fiche statistiques, indicateur 5. Fragile |
| `SOU-C1` | `hauteur_recuperations_A` | `bloc-hauteur-1` puis `bloc-hauteur-5` | écart au-dessus de 0 | — | mètres | 1 | Fiche tactique, C1 |
| `SOU-C4a` | `passes_entre_les_lignes_B` | `compacite-1` puis `compacite-5` | — | écart au-dessous de 0 | passes par match | 1 | Fiche tactique, C4. Non décidable en l'état |
| `SOU-C4b` | `part_passes_sans_gain_B` | `compacite-1` puis `compacite-5` | écart au-dessus de 0 | — | % | 1 | Fiche tactique, C4 |
| `SOU-C5a` | `part_passes_recues_couloirs_B` | `bloc-large` puis `bloc-etroit` | écart au-dessus de 0 | — | % | 1 | Fiche tactique, C5 |
| `SOU-C5b` | `centres_par_match_B` | `bloc-large` puis `bloc-etroit` | écart au-dessus de 0 | — | centres par match | 1 | Fiche tactique, C5 |
| `SOU-C6a` | `part_passes_longues_A` | `relance-courte` puis `relance-longue` | écart au-dessus de 0 | — | % | 1 | Fiche tactique, C6 |
| `SOU-C6b` | `taux_passes_reussies_A` | `relance-courte` puis `relance-longue` | — | écart au-dessous de 0 | % | 1 | Fiche tactique, C6 |
| `SOU-C6c` | `passes_par_sequence_A` | `relance-courte` puis `relance-longue` | — | écart au-dessous de 0 | passes par séquence | 1 | Fiche tactique, C6 |
| `SOU-C9` | `distance_tirs_A` | `tirs-de-loin-1` puis `tirs-de-loin-5` | écart au-dessus de 0 | — | mètres | 1 | Fiche tactique, C9 |
| `NSO-C2` | `part_passes_camp_adverse_B` | `bloc-hauteur-1` puis `bloc-hauteur-5` | — | écart au-dessous de 0 | % | 1 | Fiche tactique, C2. Sans source |
| `NSO-C8` | `duels_aeriens_par_match` | `relance-courte` puis `relance-longue` | écart au-dessus de 0 | — | duels par match | 2 | Fiche tactique, C8. Sans source |
| `NSO-C10` | `tacles_tentes_par_match_A` | `agressivite-1` puis `agressivite-5` | écart au-dessus de 0 | — | tacles par match | 2 | Fiche tactique, C10. Sans source |
| `EXE-F1` | `hauteur_dernier_defenseur_A` | `bloc-hauteur-1` puis `bloc-hauteur-5` | écart au-dessus de 0 | — | mètres | 1 | Fiche tactique, F1 |
| `EXE-F2a` | `longueur_bloc_A` | `compacite-1` puis `compacite-5` | — | écart au-dessous de 0 | mètres | 1 | Fiche tactique, F2 |
| `EXE-F2b` | `largeur_bloc_A` | `bloc-large` puis `bloc-etroit` | — | écart au-dessous de 0 | mètres | 1 | Fiche tactique, F2 |
| `EXE-F3` | `largeur_avec_ballon_A` | `largeur-1` puis `largeur-5` | écart au-dessus de 0 | — | mètres | 1 | Fiche tactique, F3 |

La colonne `etape` donne ici l'étape où le test devient mesurable. La convention M9 propose que les six tests chiffrés de l'étape 1 ne comptent qu'à partir de l'étape 2 : si Raphaël la valide, leur `etape` vaudra 2 dans `seuils.md`.

### Ce qu'un test qui compare deux scénarios demande de plus à l'outil

Le plan technique laisse ce point ouvert (« Les seuils : un seul fichier »). Voici ce dont ces tests ont besoin ; la forme exacte se règle avec la Technique.

1. **Deux scénarios par ligne.** La colonne `scenario` nomme le premier et le second, dans cet ordre.
2. **Un sens au lieu d'une fourchette.** Une colonne de plus, ou une écriture convenue de `minimum` et `maximum`, pour dire « l'écart doit être au-dessus de 0 » ou « au-dessous de 0 », zéro exclu.
3. **La règle des dix paquets (M3).** L'outil découpe les graines en dix paquets égaux, calcule la grandeur par paquet dans chaque scénario, et compte les paquets où l'écart va dans le sens attendu. Le nombre de paquets et le nombre exigé sont écrits dans le fichier des seuils, pas dans le code.
4. **Tous les scénarios dans un seul lot.** `./simu lot --matchs 1000` joue chaque scénario nommé dans le fichier des seuils, sur les mêmes graines, et le dit à l'écran. Aujourd'hui, la commande ne joue que le scénario par défaut.
5. **Ce que la ligne affiche.** La grandeur dans chaque scénario, l'écart, et « 10 paquets sur 10 » ou « 7 paquets sur 10 », puis VERT ou ROUGE. Le détail par paquet va dans le fichier du lot, pour que Raphaël puisse le relire.
6. **Des grandeurs par équipe.** Les mesures portent sur l'équipe A ou sur l'équipe B : le nom de la grandeur le dit.
7. **Trois façons de résumer un lot** pour les tests chiffrés : un total divisé par le nombre de matchs, un rapport de deux totaux, un écart typique entre matchs (`FRA2`).
8. **Les nombres à virgule** (2,5 ; 13,5) : à écrire comme l'outil les attend ; à fixer avec la Technique.

## Ce que les deux remarques de l'auteur de la spécification changent pour cette liste

**La part de tirs cadrés dépend de deux valeurs de réglage.** C'est exact, et cela affaiblit `FRA1` plus que la fiche de recherche ne le disait. Ce que j'en fais : le test reste dans la liste, classé fragile, avec trois réserves écrites dans sa fiche ; je propose qu'il ne puisse pas valoir un progrès à lui seul (M10) ; je ne change ni sa fourchette ni sa formule. Ce que cela ne change pas : tout test chiffré se règle par des valeurs, c'est le travail d'équilibrage. La différence est de degré. La réussite des passes sort de plusieurs mécanismes à la fois (placement, choix, erreur, interception) ; la part de tirs cadrés sort presque d'un seul. Les tests de sens, eux, ne se gagnent pas en tournant une valeur sans mécanisme derrière.

**Un porteur qui, dans son camp, préfère conduire que passer.** Je l'ai refait à la main sur un cas, avec les valeurs de départ et sans le bruit (porteur libre à 25 mètres de son but, aucun adversaire proche, tous les attributs à 50 ; ce n'est pas une mesure). Conduire vers l'avant est noté 0,009. Une passe de 15 mètres à un partenaire libre est notée −0,012 si elle est latérale, 0,005 si elle gagne 10 mètres de terrain, 0,017 si elle va droit devant : elle ne bat la conduite que si elle gagne au moins 12 de ses 15 mètres. La raison : une perte dans son camp pèse lourd dans la note, et la conduite libre est estimée plus sûre (0,95) que la passe (0,86). La remarque est donc exacte pour toutes les passes latérales, en retrait ou peu avancées. À l'étape 1, la conduite est en plus sans aucun risque réel (règle R61).

Ce que cela change pour la liste : rien dans les fourchettes, que je ne déplace pas. Ce que cela annonce : au premier lot, `ETA1` risque d'être rouge par le bas et `ETA4` rouge par le haut. Ce sont des valeurs de départ à régler, une à la fois, pendant les cycles (`conduite.*`, `passe.reussite_base`, `passe.perte_par_metre`, `decision.poids_risque`, `valeur.*`) ; si aucune valeur n'y suffit, la règle retourne à son auteur. C'est aussi ce qui motive la convention M9.

## Ce qui manque dans la spécification

Je n'ajoute ni événement ni champ. Voici ce qu'il faudrait pour que tout soit décidable ou sans ambiguïté.

| N° | Ce qui manque, précisément | Tests touchés | Effet tant que cela manque |
|---|---|---|---|
| 1 | Une définition de la « ligne du milieu » : quels joueurs la forment. La spécification ne définit que la ligne défensive (règle R22) | `SOU-C4a` | Non décidable |
| 2 | Dans l'en-tête du journal, pour chaque équipe : les numéros des membres de la ligne défensive et de son meneur. La règle R22 les calcule, mais ils ne sont montrés que dans la visionneuse | `SOU-C4a` ; `EXE-F1` s'en passe en mesurant le joueur le plus bas | Non décidable pour `SOU-C4a` |
| 3 | Événement `tir`, champ `issue` : la valeur `sans_suite` est citée dans « Cas limites » (fin de période pendant un tir) mais absente du tableau des événements | `ETA3`, `ETA4`, `FRA1`, `SOU-C9` | Formules écrites pour les trois issues du tableau ; à ajuster si `sans_suite` existe |
| 4 | Événement `duel`, champ `equipe` : la spécification ne dit pas en toutes lettres que c'est l'équipe du vainqueur (`joueur`). Le test a besoin de l'équipe du `defenseur` | `NSO-C10` | Décidable si `equipe` est bien celle du `joueur` : on en déduit celle du `defenseur` par l'`issue` |
| 5 | En-tête du journal : il donne les joueurs et leur numéro, pas qui est le gardien. « Joueur de champ » se lit donc dans le fichier d'équipe (champ `gardien`) | Les quatre `EXE` | Décidables si le module Mesures lit aussi l'entrée du match |

Deux demandes de la spécification à la Technique ne sont pas encore confirmées, et la liste en dépend :

- **le champ `equipe` sur tout événement** (demande 1) : sans lui, aucun test par équipe n'est calculable, puisque les deux équipes portent les mêmes numéros ;
- **le contenu des lignes `trame`** (demande 3 : position de chaque joueur, état du ballon) : sans lui, les quatre tests `EXE` et `SOU-C4a` ne sont pas calculables.

## Écartés, et pourquoi

### Indicateurs de la fiche statistiques

| Indicateur | Pourquoi il n'est pas retenu | Quand il pourra revenir |
|---|---|---|
| Buts, conversion des tirs, arrêts, buts attendus | Exclus par décision : ils dépendent d'un vrai gardien | Étape 7 |
| Écart-type des tirs d'un match à l'autre (4,7 à 5,4 par équipe) | Établi dans la fiche, mais écarté par moi : entre deux équipes égales aux réglages identiques, la dispersion ne contient pas ce qui la fait dans le réel (écarts de niveau et de résultat, fiche statistiques, section 3). Un rouge serait attendu, un vert ne prouverait rien. C'est la même réserve que pour `FRA2` (raisonnement de l'Équilibreur, sans source) | Dès qu'un lot jouera des équipes de forces inégales. Raphaël peut le réintégrer : les établis passeraient de 5 à 6 tests, toujours sur 4 indicateurs |
| Tirs par équipe et par match (11,5 à 14) | C'est `ETA3` divisé par deux | — |
| Part de tirs cadrés d'une équipe qui gagne ou domine (42 à 46 %) | Suppose un vainqueur ou une équipe plus forte | Étape 7, équipes inégales |
| Passes par minute de jeu effectif | À vérifier : un seul fournisseur, par calcul | Quand un second fournisseur aura été lu |
| Tirs par minute de jeu effectif | À vérifier : un seul fournisseur | Idem |
| Passes ou taux de passes réussies d'une équipe à l'autre ; taux de passes réussies d'un match à l'autre ; passes vers l'avant | À vérifier : une seule source, ou source non comptée | Idem, et avec des équipes inégales |
| Possession sur une saison ; équipe hégémonique | À vérifier ; exige des équipes inégales | Boucle de saison |
| Temps de jeu effectif | Établi, mais ce n'est pas une mesure du moteur : la règle R4 le fixe | Étape 6, quand les arrêts de jeu existeront |
| Passes longues (part, nombre, réussite), longueur moyenne des passes | À vérifier : un seul fournisseur à définition claire, une source contraire. La borne de 32 mètres ne sert qu'à définir `SOU-C6a` | Quand un second fournisseur aura été lu |
| Duels, total ; taux de duels gagnés | Définitions incompatibles : aucune fourchette possible | Quand une définition commune à deux fournisseurs aura été lue |
| Duels aériens (nombre, part gagnée) | À vérifier ; unité non confirmée | Idem. Comptés seulement dans `NSO-C8`, pour un sens |
| Tacles, interceptions, dégagements | À vérifier : un seul fournisseur, par joueur | Idem |
| Dribbles | À vérifier ; sources contraires sur la réussite | Idem |
| Lieu des tirs (part dans la surface, distance moyenne) | À vérifier ; sources contraires sur la distance. La distance ne sert qu'à `SOU-C9`, pour un sens | Idem |
| Centres | Définitions incompatibles. Comptés seulement dans `SOU-C5b`, pour un sens | Étapes 3 et 7 pour leur devenir |
| Séquences (passes, durée, vitesse) | À vérifier : un seul fournisseur. Les passes par séquence ne servent qu'à `SOU-C6c`, pour un sens | Idem |
| Passes contrées | À vérifier : une seule source | Idem |
| Tirs contrés, pertes de balle, récupérations | Inconnu : aucun chiffre lu | Idem |
| Écart entre équipes extrêmes pris comme borne haute d'un effet (fiche statistiques, section 4) | Raisonnement de la fiche, sans source ; toutes ses lignes sont « à vérifier ». Aucune taille d'effet n'en est tirée (M4) | Si une source isole un jour l'effet d'un réglage |
| Dimensions moyennes d'une équipe (source R16) | Phases avec et sans ballon non séparées ; à confirmer par la Recherche | Idem |

### Effets de la fiche tactique

| Effet | Pourquoi il n'est pas retenu | Quand il pourra revenir |
|---|---|---|
| C3. Bloc bas, tirs concédés de plus loin et plus encombrés | Sens sourcé en partie, sources partagées : un rouge ne dirait pas qui a tort. Mesurable pourtant dès ces étapes (`tir.position`, `tir.issue` `contre`), sur la paire `bloc-hauteur` déjà jouée | Dès que la Recherche départage ses sources, ou tout de suite si Raphaël le veut comme test de sens |
| C7. Jeu court, pertes près de son but | Effet partiel sans plan de pressing : à observer, pas à juger (fiche tactique, point 5) | Étape 4 |
| C4, troisième mesure : réussite des passes adverses vers l'intérieur du bloc | « L'intérieur du bloc » n'est défini nulle part | Avec le point 1 de « Ce qui manque » |
| C6 : durée des séquences, vitesse de progression | Même effet que `SOU-C6c`, et la vitesse demande une définition de plus | Étape 4, avec les transitions |
| C9 : part des tirs hors de la surface ; C2 : position moyenne du ballon ; C10 : défenseurs éliminés, fautes | Même effet qu'un test retenu : une mesure par effet suffit, sauf pour les cinq effets les plus solides | À la demande |
| F3, première moitié : équipe plus étalée avec le ballon que sans | Vrai par construction des photos de `base-442` : ce ne serait pas un test | Avec une vraie tactique dessinée par un joueur |
| Le coulissement du bloc | Sens seulement, aucun réglage ne le commande. Vérifié à l'œil par la situation S04 | — |
| Les quatorze effets que la fiche tactique écarte elle-même (ligne haute et profondeur, piège du hors-jeu, décrochages, présence dans la surface, valeur des centres, pressing, contre-pressing, contre-attaques, structure de sécurité, circuits et rotations, coups de pied arrêtés, gardien, fatigue et confiance) | Ils exigent ce que ces étapes n'ont pas | Étapes 3 à 7, selon son tableau « Les effets écartés » |

### Autres

| Quoi | Pourquoi | Quand |
|---|---|---|
| Les cibles du chapitre 7 hors tirs et passes (buts, avantage à domicile, part des buts sur coups de pied arrêtés, répartition par minute) | Étapes 6 et 7 | Étapes 6 et 7 |
| Le test à l'œil discuté au board (dix paires de matchs, huit sur dix) | C'est un jugement à l'œil : la fiche de mission demande des tests sans jugement à l'œil. Il reste le seul juge de « ça se voit » (M4) | À décider par Raphaël, hors de cette liste |

## Contrôles techniques, hors compte

Ce ne sont pas des tests de football. Ils ne comptent ni dans le compte de ce fichier, ni dans « N verts sur M ».

- **Rejeu à l'identique.** `./simu match --graine 42` lancé deux fois : même ligne « Empreinte ».
- **Anomalies techniques.** Sous le tableau de `./simu lot --matchs 1000` : 0 attendu. Sinon le tableau n'est pas à lire.
- **Durée de jeu effectif.** Dans tout match, le ballon en jeu dure exactement deux fois `match.jeu_effectif_par_periode` (critère 6 de la spécification). C'est vrai par construction : un contrôle du code.
- **Proposition, à confirmer avec la Qualité : un contrôle de symétrie.** Dans le scénario `base`, les deux équipes sont identiques. Si une grandeur (passes tentées, tirs, possession) est plus grande pour A que pour B dans les dix paquets, ou l'inverse, le moteur favorise une équipe : c'est un défaut du code, pas un réglage.

## À VALIDER PAR RAPHAËL

1. **Quelle lecture du compte vaut pour le garde-fou « moins de cinq tests ».** En tests ou en indicateurs distincts ; avec ou sans les fragiles ; avec ou sans les tests de sens. Les chiffres sont en tête.
2. **Les conventions M1 à M10.** En particulier : dix paquets sur dix (M3) ; aucune taille d'effet exigée (M4) ; les tests chiffrés ne comptent qu'à partir de l'étape 2 (M9) ; le test des tirs cadrés ne vaut pas un progrès à lui seul (M10).
3. **`ETA5`, les fautes.** Le garder comme test établi sous condition, alors que le moteur ne connaît que les fautes de tacle et que la comparaison est affaiblie, ou le compter à part.
4. **Les trois tests de sens sans source** (`NSO-C2`, `NSO-C8`, `NSO-C10`) : les garder dans le tableau, ou les sortir.
5. **L'écart-type des tirs** : je l'ai écarté ; il peut revenir.
6. **L'effet C3** : écarté parce que les sources sont partagées ; il peut entrer comme test de sens sans coûter un match de plus.
7. **La borne de la passe longue** : 32 mètres (M7), question déjà posée par la fiche statistiques.
8. **Les points de la spécification dont la liste dépend** : Q1 à Q7, points 8, 13 et 14. Le tableau « Ce que devient le compte » dit ce que chaque réponse change.

## Comment vérifier ce fichier

Rien n'est lançable : le moteur n'existe pas. Trois contrôles à la lecture.

1. Ouvrir `recherche/statistiques/01-reperes-moteur-etapes-1-2.md`, section 5, tableau « Le repère proposé pour chaque indicateur ». Les sept fourchettes des tests `ETA1` à `ETA5`, `FRA1` et `FRA2` doivent s'y retrouver à l'identique, sur des lignes au statut « Établi ». Aucune ligne « À vérifier » ne doit apparaître comme seuil ici.
2. Dans le tableau récapitulatif, compter les lignes par préfixe : 5 `ETA`, 2 `FRA`, 9 `SOU` dont une non décidable, 3 `NSO`, 4 `EXE`. On doit retrouver les 22 du compte en tête.
3. Ouvrir la spécification, tableau « Sortie : les événements du journal ». Chaque nom entre accents graves dans une formule (`passe`, `remise`, `arrivee`, `tir`, `possession`, `duel`, `declencheur`, `faute`, `centre`, `phase`, `ballon_mort`, `remise_en_jeu`, `debut_de_periode`, `sens`) doit s'y lire tel quel.
